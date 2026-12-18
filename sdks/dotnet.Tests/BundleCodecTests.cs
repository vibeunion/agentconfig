using Xunit;
using AgentConfig;
public class BundleCodecTests {
 [Fact] public void ParsesPlainEmbeddedSecret(){var json="""{"schema":"agentconfig-bundle","v":1,"created":1,"trust":"shared","credentialMode":"embedded","capabilities":[],"payload":{"alg":"none","ct":"eyJzZWNyZXRzIjp7InAiOnsiYXBpS2V5IjoieCJ9fX19"},"pub":{"mcp":[],"models":[],"skills":[],"prompts":[],"agents":[],"resources":[]}}""";var b=BundleCodec.Parse(json);Assert.Equal("embedded",b.CredentialMode);Assert.Equal("x",b.Secret.GetProperty("secrets").GetProperty("p").GetProperty("apiKey").GetString());}
}