using FluentAssertions;
using HelseId.Library.ClientCredentials;
using HelseId.Library.Configuration;
using HelseId.Library.Selvbetjening.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace HelseId.Library.Selvbetjening.Tests.IntegrationTests;

[TestFixture]
public class ServiceProviderIntegrationTests
{
    private IServiceProvider _serviceProvider = null!;

    [SetUp]
    public void SetUp()
    {
        var serviceCollection = new ServiceCollection();

        var config = new HelseIdConfiguration
        {
            ClientId = "client id",
            Scope = "scope",
            IssuerUri = "sts"
        };
        
        var privateKey = """
                         {
                             "p": "9MgTDi8N9uhj_Zl44m_YLSHLC1iMdyD4ROWwYYW0G8KqzFUlX4O5UGVbYTFmxMNrNPwJz2-4p2cvAo0Wcb-cbvDh_FJgyOoPWggxsa1KHNXinGWMgomrFCZoNgcZnsNeYyzV75LfWzh_CMetyDCNdTH8uU-FGuhyRVKLoN6WXgTBcI3cXWv9KND5dn2Yqi-I89ULec3GeBomG471cEVbBpW54itZNSjeH3nViDILX2j3di58lAszJQIMN7_f0iJnRUmOcgWggRlRqx38gIoQUxCSwpxcZ-1w-0yQO6JsRxa6oJRS0b24M7DxB7ZhMSDXcY8sXComgQmXckgghqTpdw",
                             "kty": "RSA",
                             "q": "unyk7L1LZuDgY1Mfp2Qop4Iqx-_Ma_fVUiVhIxwhW87ovE1WD1rGi1b03SgrEWrQXqvnsgCcsbBo9YjDbepECHcTMYqKEyB3L1T5kU2J9Auht5rzWiCmzmpELPdlyaO3VX3y7kh2j8fUOlC1Sl3_eHYkA7UU84w-wmOpUK8qng0AyBxMHh_aOGrJ3JhbWSQVvThHn75-tUo3YOuDTqdUYVge6Q7AEdGBpDkcmNUfXw3YunSWwKJpcnSHM_qKIYi5bmyF-gHhRiKTy8a4vxiBg-RpJ3qoWlsxXBOehpEqmuSrDSb6_DP6YrA6vxxPhCNiawxYq2WUE850xgCgz3IW_w",
                             "d": "AbK0eIFNgSGDZwGeRyhLazkLmZ00Lcu9Ac4LxYEOW6eePvpN5vqjHTaANLLyhj641fAn9p0Abs2XIT9CEGqX966-AL28ii12vOSLy5aRyY_9fVrc-ubQjVjm9YJXLZStc0-077Qo69S86f3DhJc3XOuzziFtOvFdcXs0xdxOecvqBv_CcCPeRqlJrgDBXcBVK1j7EqdiPl3ZSiO2sixD2uEamvcWSraMje08QkFguxFgrsCbbpDZK5Sx7TRway7Ip9at7l4Bw7ieckbjFjQxUa6265jFSo0LseBsWc8S0E1vAPSj7IIt4XHiJ8s_6w9angi0BnTpeLp21TJ9hq6O_XFQfnYLBQ2RkL6IG_hyarrVYNBCE3FrGyqbUas62DyjJNz26yL1pD-xBkkqgpe0SREKijKNRrok87yeDsOUMKOqH0O5PkXHdHdT2SXu0rq702vErWMZG3t6v-Exw-BYHJG6r9mmNkI9ok5MMwnIZqg9ibkvtlEsn-zEcaJyge7cMn3Qu1opydDfv5mwJBZAyu18m-FWcHsYvaKG5DN4jYRBYiTxM8kWDJ-3Q6wNoP1UWWkgBYCeGr6NA-xCOYBwWGTzTW7a7F6WSjot6LqqRT_nzknUdxG1Qiq7YHAUo69O-Fo7KbDiaaOPaqIvHbFyOPrfM0ak3hn1DtEhYYCrbkM",
                             "e": "AQAB",
                             "use": "sig",
                             "kid": "0MYq2Esy1A0dhZjL5XRuHQyAWYZ9NEqc7dkWHt9oBNM",
                             "qi": "mYhixMP1n6-7MGvimZsJ1_NPHqTOqT5R0WoznDO7Kd1J6UmRI5ogbKNSLExpXW5rU4qKFzV3TDEOaQCpOnTekeNg-oWG73fY8H5Yce0XPhS-OFNj7oBADlVDzkbAfUe4rOKjW5SJNCHSb6A0P92JjsVm9uC7v0MH0qDhMeeNSAwoMWVKAGrU16BOCMB-SNSY39WmufcWcWj6vhfCQCUVtRdGQFUU4EndSO1_V1yv8hHpyptZaE0TZXnVDHVhzb8-1nGZEPKUrgu7_oFZgNeNyoCPBE1YzjEd84yMZ9TCn-cUb6bX3slJtdtaO-ku_LHV7hsyFAV-uCRTCszkSO57aA",
                             "dp": "YoiLSyFb4LEpVvNJevUEsx4wSq_pUyb9aVaASrF0j9wrvrbjpXAzz44NW7F0Ke50IE74b_0L-q8JeGBs0XsNMIdcoKJUfWvipB46Sshz1emvH7-s8PsT17eiKWVwRb1lKEzrDVY0_NZgJJukc7o_pxZpIftFnFBHd2pD9IzFQLFvYKxqMVz_-kcstCrYomEiIuz2gqB3rO7xuhQw7nGss5jfy5Ahh8mcqFT1xK5Ib66kNnl-AmYDv3j0jBh7s23P3k8-vN1Q_8a-XkBi3Sc2bQl12krw05D78tyeDrNSHMekdnFeaTmShZRLYgxjUVBkCT1V4P_CohzHTuSD209U_w",
                             "alg": "PS512",
                             "dq": "IN2iu05JIaJ0KU0XAQs31v2ryHzMjCKrZ8TKr8NfZay7e6QtjJs07o2ureNMY89tVaH6PXa6Jt6uQMePmal1wAAsU8jUuLY6Cw9wxFjj_SynnZIjXTjv7OTxivM27yh5QQnnbHM84e4Xywc6TBbw1SwNANJDFQEcdmnWBzA31I76GkpSZ-S5MsQvOz9mqfkgE679gHu0HQMta1lWVOBMkLNVD0HYO8uui2C9V3oIA1qPXZz6jIyTBObghRqciXhtJbbejccTCqdBYOJu4M7S1InGtnx5eyMjOdUDVTf0SEQQmUrLZPNMJ2RjlhbJNMJ_r9oHLn3CcRMrpVGrBaRXxQ",
                             "n": "slCMdBK1Zm6PXqOzXcyiZtHx6e7u5Rk6WMl52OEOXHJ8CjwAsMRwAKmUnKx0KbHEywqAYItm1jYJHyDm4sbvlSY5S_vEZ7KadcJX6vvY1wNDCy3KqSkVBvRaaSG2YSfsomr_TpdJ3yCBbVkD4MxrhrFBB1sBV1Pg2DDVvJjkmbw_DT5nvLC3fYtmTDpRA-_4UkOGmQY73hL5TyCK7RMA1q1MnGcQM91oV7HPzH6-Q-PXMscEn8La-MQyfpIem_ScyLh9yJlNIJp26Z4IE7jCYRCdJg_elA2OGWXxkxA2N6QpLcEb_rrL3-iJhxPwtC9zIrXnIEGZ4QuXrDUhF0rjqbNYJtQxgW_slv1kk9gg3QqqdebYKRj5n1NllmYemadjmBcgncHM_Ntlgf7ux7NYrOxiBY9_YPcBzgULjDLU1MxhvBlwTB_63_Nx9KhTfwQGC9pMM81x6R3uy57G_KSSnJFaVnqyuuM0ZcZRQQ90mhJI6GNdaNP60tOazo5ti7qIh7E6si588V7W9_eMUu2-A_WRo3mp5MGaUXRTjljupiOXYOfWGwlMtBXa-bmJiwopBDuPr00iLBlaoY_NrTVG-QjoE0GOgsRYkxXl8Sq3FdRFv4IL5u1S9e8qBmta1JhVlQPgw2zvff1mtL1Tr5XFM2DiyhUyl9k0vX_cj3pSx4k"
                         }
                         """;
        
        serviceCollection
            .AddHelseIdClientCredentials(config)
            .AddJwkForClientAuthentication(privateKey)
            .AddSelvbetjeningKeyRotation();
        
        _serviceProvider = serviceCollection.BuildServiceProvider();
    }

    [Test]
    public void GetService_does_not_throw_for_selvbetjening_secret_updater()
    {
        Action getService = () => _serviceProvider.GetService<ISelvbetjeningSecretUpdater>();

        getService.Should().NotThrow<Exception>();
    }
}
