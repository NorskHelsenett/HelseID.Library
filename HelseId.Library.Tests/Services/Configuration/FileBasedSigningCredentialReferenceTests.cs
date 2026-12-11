using HelseId.Library.Services.Configuration;
using HelseId.Library.Tests.PrivateKeys;

namespace HelseId.Library.Tests.Services.Configuration;

[TestFixture]
public class FileBasedSigningCredentialReferenceTests : PrivateKeysTests
{
    [Test]
    public async Task GetSigningCredential_returns_valid_signing_credental()
    {
        string jwkFile = "";
        try
        {
            jwkFile = await SetupFileWithContent(GeneralPrivateRsaKey);
            var signingCredentialReference = new FileBasedSigningCredentialReference(jwkFile);
            var signingCredential = await signingCredentialReference.GetSigningCredential();

            signingCredential.Algorithm.Should().Be(PsAlg);
        }
        finally
        {
            File.Delete(jwkFile);
        }
    }

    [Test]
    public async Task GetSigningCredential_throws_HelseIDException_when_file_contains_invalid_jwk()
    {
        string jwkFile = "";
        try
        {
            jwkFile = await SetupFileWithContent("not a jwk");

            var signingCredentialReference = new FileBasedSigningCredentialReference(jwkFile);
            Func<Task> getSigningCredential = signingCredentialReference.GetSigningCredential;

            var expectedMessage = $"The file {jwkFile} does not contain a valid Json Web Key";
            await getSigningCredential.Should()
                .ThrowAsync<HelseIdException>()
                .WithMessage(expectedMessage)
                .WithInnerException(typeof(ArgumentException));
        }
        finally
        {
            File.Delete(jwkFile);
        }
    }

    private static async Task<string> SetupFileWithContent(string content)
    {
        var fileName = Path.GetTempFileName();
        await File.WriteAllTextAsync(fileName, content);
        return fileName;
    }
}
