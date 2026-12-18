using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace AgentConfig;
public sealed record AgentConfigBundle(JsonElement Raw, string Trust, string CredentialMode, JsonElement Public, JsonElement Secret);
public static class BundleCodec {
 public static AgentConfigBundle Parse(string input,string? password=null) {
  var text=input.Trim();
  if(text.StartsWith("agentconfig://",StringComparison.OrdinalIgnoreCase)){var uri=new Uri(text);var raw=uri.Query.TrimStart('?').Split('&').Select(x=>x.Split('=',2)).FirstOrDefault(x=>x[0]=="bundle")?.ElementAtOrDefault(1);text=Encoding.UTF8.GetString(B64Url(Uri.UnescapeDataString(raw??throw new FormatException("Missing bundle parameter"))));}
  using var doc=JsonDocument.Parse(text); var root=doc.RootElement.Clone();
  var trust=root.TryGetProperty("trust",out var t)?t.GetString()??"shared":"shared"; var mode=root.TryGetProperty("credentialMode",out var cm)?cm.GetString()??"none":"none"; var pub=root.GetProperty("pub").Clone(); var p=root.GetProperty("payload"); JsonElement secret;
  if(p.GetProperty("alg").GetString()=="none") secret=JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(p.GetProperty("ct").GetString()!))).RootElement.Clone();
  else { if(password is null) throw new CryptographicException("Password required"); secret=JsonDocument.Parse(Decrypt(p,password)).RootElement.Clone(); }
  return new(root,trust,mode,pub,secret);
 }
 static string Decrypt(JsonElement p,string password){var salt=Convert.FromBase64String(p.GetProperty("salt").GetString()!);var iv=Convert.FromBase64String(p.GetProperty("iv").GetString()!);var all=Convert.FromBase64String(p.GetProperty("ct").GetString()!);var key=Rfc2898DeriveBytes.Pbkdf2(password,salt,p.GetProperty("iterations").GetInt32(),HashAlgorithmName.SHA256,32);using var aes=new AesGcm(key,16);var ct=all[..^16];var tag=all[^16..];var plain=new byte[ct.Length];aes.Decrypt(iv,ct,tag,plain);return Encoding.UTF8.GetString(plain);}
 static byte[] B64Url(string v)=>Convert.FromBase64String(v.Replace('-','+').Replace('_','/')+new string('=',(4-v.Length%4)%4));
}