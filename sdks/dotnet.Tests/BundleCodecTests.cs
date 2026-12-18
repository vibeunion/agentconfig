using Xunit;
using AgentConfig;
using System.Text;
public class BundleCodecTests {
 [Fact] public void ParsesPlainEmbeddedSecret(){var secret = """{"secrets":{"p":{"apiKey":"x"}}}"""; var ct = Convert.ToBase64String(Encoding.UTF8.GetBytes(secret)); var json = $"""{{"schema":"agentconfig-bundle","v":1,"created":1,"trust":"shared","credentialMode":"embedded","capabilities":[],"payload":{{"alg":"none","ct":"{ct}"}},"pub":{{"mcp":[],"models":[],"skills":[],"prompts":[],"agents":[],"resources":[]}}}}""";var b=BundleCodec.Parse(json);Assert.Equal("embedded",b.CredentialMode);Assert.Equal("x",b.Secret.GetProperty("secrets").GetProperty("p").GetProperty("apiKey").GetString());}
}