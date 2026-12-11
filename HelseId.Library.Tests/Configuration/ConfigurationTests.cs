using System.Security.Cryptography.X509Certificates;
using HelseId.Library.Services.Configuration;
using HelseId.Library.Tests.PrivateKeys;

namespace HelseId.Library.Tests.Configuration;

public abstract class ConfigurationTests : PrivateKeysTests
{

    protected const string ClientId = "294c7ab7-a22e-4a79-aea3-34edddf5b85d";
    protected const string Scope = "openid profile offline_access";
    protected static string StsUrl { get; } = "https://helseid-sts.test.nhn.no";
    protected HelseIdConfiguration HelseIdConfiguration { get; set; }
    
    protected StaticSigningCredentialReference CredentialReference { get; set; }
    protected StaticSigningCredentialReference CredentialWithEcKey { get; set; }
    protected StaticSigningCredentialReference CredentialWithInvalidKey { get; set; }
    
    protected PayloadClaimParameters PayloadClaimParameters { get; set; }

    protected static StaticSigningCredentialReference GetX509CredentialReference()
    {
        X509Certificate2 certificate = X509CertificateGenerator.GenerateSelfSignedCertificate("HelseID self-signed certificate", X509KeyUsageFlags.NonRepudiation);

        var x509SigningCredentials = new X509SigningCredentials(certificate, "PS512");
        var key = x509SigningCredentials.Key as X509SecurityKey;
        var jsonWebKey = JsonWebKeyConverter.ConvertFromX509SecurityKey(key, representAsRsaKey: true);
        var signingCredental = new SigningCredentials(jsonWebKey, "PS512");
        
        return new StaticSigningCredentialReference(signingCredental);
    }
    
    [SetUp]
    public void SetUpConfiguration()
    {
        HelseIdConfiguration = new HelseIdConfiguration { ClientId = ClientId, Scope = Scope, IssuerUri = StsUrl };

        CredentialReference = new StaticSigningCredentialReference(new SigningCredentials(new JsonWebKey(GeneralPrivateRsaKey), "PS512"));
        CredentialWithEcKey = new StaticSigningCredentialReference(new SigningCredentials(new JsonWebKey(GeneralPrivateEcKey), "ES512"));
        CredentialWithInvalidKey = new StaticSigningCredentialReference(new SigningCredentials(new JsonWebKey(InvalidPrivateKey), "EdDSA"));
        
        PayloadClaimParameters = new PayloadClaimParameters
        {
            UseSfmId = true,
        };
    }
}
