using HelseId.Library.Tests.Configuration;
using HelseId.Library.Tests.Mocks;
using Microsoft.IdentityModel.JsonWebTokens;

namespace HelseId.Library.Tests.Services.JwtTokens;

[TestFixture]
public class SigningTokenCreatorTests : ConfigurationTests
{
    private SigningTokenCreator _signingTokenCreator = null!;
    private PayloadClaimsCreatorMock _claimsCreatorMock = null!;

    [SetUp]
    public void Setup()
    {
        _claimsCreatorMock = new();
        _signingTokenCreator = new SigningTokenCreator(new HelseIdConfigurationGetterMock(HelseIdConfiguration), CredentialReference);
    }

    [Test]
    public async Task CreateSigningToken_sets_parameters_and_configuration_to_signing_token_creator()
    {
        await _signingTokenCreator.CreateSigningToken(_claimsCreatorMock, PayloadClaimParameters);

        _claimsCreatorMock.PayloadClaimParameters.Should().BeEquivalentTo(PayloadClaimParameters);
        _claimsCreatorMock.HelseIdConfiguration.Should().BeEquivalentTo(HelseIdConfiguration);
    }

    
    [Test]
    public async Task CreateSigningToken_creates_a_jwt_token()
    {
        var jwt = await _signingTokenCreator.CreateSigningToken(_claimsCreatorMock, PayloadClaimParameters);

        jwt.Should().NotBeNullOrEmpty();
        jwt.Should().StartWith("eyJhbGciOiJQUzUxMiIsImtpZCI6IlZ6di1IT2g1R1haUVVTTWlfTG1WNGY3dlFfd2dQOWFnZDRoRGEyeEcyMmciLCJ0eXAiOiJjbGllbnQtYXV0aGVudGljYXRpb24rand0In0.eyJpc3MiOiJkMDYxMmIyNy0xNzFkLTRlNjEtODdmMS05YjU3NGMwMmQxOTUiLCJzdWIiOiJkMDYxMmIyNy0xNzFkLTRlNjEtODdmMS05YjU3NGMwMmQxOTUiLCJqdGkiOiIzYWZiM2Y1Zi04MzVlLTQ5YzAtOTczNi1kN2JhNTUwMmE4M2EifQ");
        jwt.Should().HaveLength(1002);
    }
    
    [Test]
    public async Task CreateSigningToken_sets_type_header_from_parameters()
    {
        PayloadClaimParameters.TokenType = "123";
        var jwt = await _signingTokenCreator.CreateSigningToken(_claimsCreatorMock, PayloadClaimParameters);
        var parsedJwt = new JsonWebTokenHandler().ReadJsonWebToken(jwt);
        parsedJwt.Typ.Should().Be("123");

    }
}
