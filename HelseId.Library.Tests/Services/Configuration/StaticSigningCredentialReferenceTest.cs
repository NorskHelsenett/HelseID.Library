using HelseId.Library.Services.Configuration;
using HelseId.Library.Tests.PrivateKeys;

namespace HelseId.Library.Tests.Services.Configuration;

[TestFixture]
public class StaticSigningCredentialReferenceTest : PrivateKeysTests
{
    [Test]
    public async Task GetSigningCredential_returns_registered_signing_credential()
    {
        var signingCredential = new SigningCredentials(new JsonWebKey(GeneralPrivateRsaKey), PsAlg);
        var signingCredentialReference = new StaticSigningCredentialReference(signingCredential);

        (await signingCredentialReference.GetSigningCredential()).Should().BeSameAs(signingCredential);
    }
}
