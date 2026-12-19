using System;
using Xunit;
using AgentConfig;
using System.Text;
using System.Text.Json;
public class BundleCodecTests {
 [Fact] public void ParsesPlainEmbeddedSecret(){var secret = """{"secrets":{"p":{"apiKey":"x"}}}"""; var ct = Convert.ToBase64String(Encoding.UTF8.GetBytes(secret)); var json = JsonSerializer.Serialize(new { schema = "agentconfig-bundle", v = 1, created = 1, trust = "shared", credentialMode = "embedded", capabilities = Array.Empty<string>(), payload = new { alg = "none", ct }, pub = new { mcp = Array.Empty<object>(), models = Array.Empty<object>(), skills = Array.Empty<object>(), prompts = Array.Empty<object>(), agents = Array.Empty<object>(), resources = Array.Empty<object>() } });var b=BundleCodec.Parse(json);Assert.Equal("embedded",b.CredentialMode);Assert.Equal("x",b.Secret.GetProperty("secrets").GetProperty("p").GetProperty("apiKey").GetString());}
}