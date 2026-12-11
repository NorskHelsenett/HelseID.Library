using Microsoft.IdentityModel.JsonWebTokens;

namespace HelseId.Library.Tests.Mocks;

public class SigningTokenCreatorMock : ISigningTokenCreator
{
    private const string PrivateEcKey = """
                                        {
                                            "kty": "EC",
                                            "d": "AU5GJySJZe3A8JYajBetUP7I-agufiCw5v3UK2csQ1dzrtsvjNaNrA6o56_1Ic4FxYFIHAUmi9o3k7Un-OStTiHz",
                                            "use": "sig",
                                            "crv": "P-521",
                                            "kid": "Rn8Qzz1GFsiKXG-2naF6YYgiH5GvxgOowvH3kAKN2xM",
                                            "x": "AHvGHRdBVgZfhlu1s8d2cgjqtBFskVNr0SDfrf2NKaDcYLNco9KMFEmhaRvIWtFh-2TKufa4KgPpxn2YXdEQTgJa",
                                            "y": "AD2jdBKdeDitBkWoaK-nZiXeUvmeeM4z4WKzPmwMIvSjgD06jK50q9TB4GvMpGuTIErkGbI9oqM3O7gCn4dR_jIJ",
                                            "alg": "ES512"
                                        }
                                        """;
    
    private static readonly SigningCredentials SigningCredentials = new(new JsonWebKey(PrivateEcKey), SecurityAlgorithms.EcdsaSha384);
    private const string ClientId = "4a863905-3648-43cb-a0ff-710a16f28164";
    public string Value { get; set; } = "";

    public IPayloadClaimsCreator PayloadClaimsCreator { get; private set; } = null!;
    public PayloadClaimParameters PayloadClaimParameters { get; private set; } = null!;

    private Dictionary<string, object> Claims { get; set; } = new()
    {
        { JwtRegisteredClaimNames.Iss, ClientId },
    };

    public Task<string> CreateSigningToken(IPayloadClaimsCreator payloadClaimsCreator, PayloadClaimParameters payloadClaimParameters)
    {
        PayloadClaimsCreator = payloadClaimsCreator;
        PayloadClaimParameters = payloadClaimParameters;
        
        var securityTokenDescriptor = new SecurityTokenDescriptor
        {
            Claims = Claims,
            SigningCredentials = SigningCredentials,
        };

        var tokenHandler = new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false };
        Value = tokenHandler.CreateToken(securityTokenDescriptor);
        return Task.FromResult(Value);
    }
}
