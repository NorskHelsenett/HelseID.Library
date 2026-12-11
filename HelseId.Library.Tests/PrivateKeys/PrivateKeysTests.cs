namespace HelseId.Library.Tests.PrivateKeys;

public class PrivateKeysTests
{
        protected const string InvalidPrivateKey = """
                                               {
                                                   "kty": "OKP",
                                                   "d": "bVM7WDQzTQ4Rl5cxZwZ9kKgExYg72lKhiJ4GwTnv-kQ",
                                                   "use": "sig",
                                                   "crv": "X25519",
                                                   "x": "wi4qHzZaqP4izZBQZYZ8Chi45hJohzmQUjxaVt-SiXI",
                                                   "alg": "EdDSA"
                                               }
                                               """;

    protected const string EcAlg = "ES512";
    
    protected const string GeneralPrivateEcKey = $$"""
                                                 {
                                                     "kty": "EC",
                                                     "d": "AS8LKfg-4Cn9IY2ylZR_49JTrn3OQt45vtH6C0_eztWkSvD9zmnbdTGr5LtW9QOzq1hLku9btjoa1MLcMpVzocbA",
                                                     "use": "sig",
                                                     "crv": "P-521",
                                                     "kid": "bovJunfKgJKHf8wAKojyXJuCI9-PmOJVMZQzE2bD_3c",
                                                     "x": "AMJmXjyQ5thdXdhPUHKT_1KRkpNm0xr5JK31bIKMjkuxtxIcVJDlMNjS6oO78-0pf-QoRonvvDf1v4MUKw86B8y5",
                                                     "y": "ABxWpfaUu4i9Y6PFyVhdAWUB0aIJ5pdVS97IV6WasSmweRzFvOTRCQFXa1xV-oGwWfxOdH7eDTmeGXw4ocZZ67Pv",
                                                     "alg": "{{EcAlg}}"
                                                 }
                                                 """;

    protected const string GeneralPublicEcKey = """{"kty":"EC","x":"AMJmXjyQ5thdXdhPUHKT_1KRkpNm0xr5JK31bIKMjkuxtxIcVJDlMNjS6oO78-0pf-QoRonvvDf1v4MUKw86B8y5","y":"ABxWpfaUu4i9Y6PFyVhdAWUB0aIJ5pdVS97IV6WasSmweRzFvOTRCQFXa1xV-oGwWfxOdH7eDTmeGXw4ocZZ67Pv","crv":"P-521"}""";
    
    protected const string PsAlg = "PS512";
    
    protected const string GeneralPrivateRsaKey = $$"""
                                                  {
                                                      "p": "uSGxuRQAFe69B0lzs4RHnWphj-380i8TYa-PeP3bzNbWE-a2vOUzTSL0A9DJdtaKrcnFOq2IZZ2LgcN4dh9fwnL7VSEbro6ypOOQYDm7pHgQH60HNP2y0L8va7cttv97RqIm29KPovrK3qr347ePb-cSetiXxcODm4fFj439eM5pqQwzXHL6OpXTqOAuTiz75r40htDrijvIm0N912lGrmEkgaV19q1t-UeNCD8NstH9Cw4pxR2oNp7PFz1FCkLUVU-BvETIYfLcaT8B1bjg32SQl1NFyJAYcWfDLcEJbs1EAB-kK6bky10vBrGYjozu-ebZO5qytB6pjObGUThizQ",
                                                      "kty": "RSA",
                                                      "q": "8WEhy21HTKnxBzjEBp3FFFid5N4A-8Pv9uKfQjxxS0LxcOfAavO7lTGy1SEVnzFkW0S37_7HD82X8XwKp1Yphag7qrd88Hc3S3r3PAiAGQKZfUjUffrdSYuh_Id0QcPz_oBnw866D5oiK2WngHc-uAkM9fW0lEXpkpcs1OPt0xcrgP27iFFeIxaqxPATMbJ_OjffuboFM9vkXzoDGgCPkoDR2GkA7Hu_zL4EPLIHqkcKOnjgXj6Hzb7wp_qqvyZBfgfWXKakNLooNJauec8mbritMiqd3wf_Cptr9jlW7PsnNad1lTha6nGOoE6tb-cdULhtCHb0674u-3hr6bvt7w",
                                                      "d": "BWnyFvNn4J2wo5Y1iismjOX3l8mWechTKRYSsurpLsn5kZjVrETeVjVjwZ6qJlEeNmnoFAP9l227pp2ptFZHCBrc8k-zBeKMar5eZyEUPaos66yDFVtG9QSIUKUoWysJEBvm12QCo1ap6VQirMDTABZr2s04M-airCRA_ZwGPgoX_bayI727cFfrsuzgEb4d50jRp6Ub4kLLHwEYKhas61JwHrM6zniM3Zc3bJvI-03AzWkbWe_yGolSHAZo4l0J4dDUwC8l3k39Gz9K2MljzP-bj5EBaArkCgXsQ8CuQbU5Sz4IAucTk8W1g8jQLm5dKGxNowylwJGmHqIE7AnbMA5dup737NAQZRgdBj0MfX8yWLROx2lRZXWYBMxmEOKVdL1EfAFzjnbs-etQ1qQLbsBPR5S2L1fQWrTfCwQQdndxoA88ZS1U2FkNh4kZSgXSkEG--VUfHwAt1hwzye9YxRJ7nXj3Tu89P4QJ94qfimC4HZYl_zBuVeVHJ66L0l-WN4BgiVAi03MkZ0D1VUr668r-HybrvwvN7FVxA9ZFqtXG2jqtZfleafp1I3j5c1BbWQjREWzDLEvF2YjyCF8pJWHXGFXYdgJ35ulj7GgdxnHTmHpqmAJHgDAvA0EQvi2CEqoCdIJnbRFOvhV_2kVFOAhR2JFmLEUUV7WAO2lM7Bk",
                                                      "e": "AQAB",
                                                      "use": "sig",
                                                      "kid": "Vzv-HOh5GXZQUSMi_LmV4f7vQ_wgP9agd4hDa2xG22g",
                                                      "qi": "EkmSFxspvScODRF56z36_Vof1_-RSGuF8Ns6AwWZp0XvzAj7N2YGaJj2j3wmDKPk0X2EV3OC9t8Flgdcu9_IcFn8jWgcC0ei-Hnosg9Ve31LUNLQo-mfN7d9g1DGoefPMB-KLu7Mhrgrmg3_GNYbIC_vvKrsty19_m1ip0wcKt1d6CJ4ah7k7wLHrI7SQAdBcK5ky7hVstUiulfsNHsYd86O-tlREatkOY4UG7x8_CeSglaMMeAf2754QGuGtQYAqKH9RrcJz3t3qDa7j9PVrFL1ldhVLNEZ5Fhe1_uJo1ftAmNcABYV_AqCPHFBWHrt7xpVOg5SMiaNyiPx0HM3-w",
                                                      "dp": "pVxNTI1qzixit6GKMSzUcuzUnCTtEChwXW7c7iuCKuMycLBBRVRMkHfKEaZqbTWQxU5WVuUt0eX4-D1K2eeINz1Q9WcPPMnFE7cX_HtU-cEsVb7Nky2QjRhYGRSTRsPIrvyjTPI0zlTI5D8-EC6jdkaloQjZ-BF8-m05r9IaN8_XXOHC9q7Uh4PQfSVQ9w8DKcV3UXxHB0ADHXwZaVFlitjGLO9IAMBEXMbmWBlJ-RHLvhY2hRTKbY9IVu-pPVMYKeNMdIfTnHm7Gl7nGql6Ys-Gv0PoLw9WZeVS1wl3jXrXZGzezQbTkjp3iLkVFS8ZPipOmwjA2lYRCAQR2_ZLeQ",
                                                      "alg": "{{PsAlg}}",
                                                      "dq": "lcm96_wjW7q1vNKIKsbrDsYzLVxq5dFgbyeQxsy1TYv8QiE-seAQTvQpUsMWJNTEvzJ0pnTHWNIvcQaVoeQBHlUYucblvF9uq-Nh2xo3S83mK-3vF0J-4e3JlukDxu_v0MYkHkmCAr6WZ7HMcRcOj6vmJBfWeJCt8m7nvjC3W-Ar-f76ygwcS8_8JvwIHTX0Z89WgW2jXtwc6s8YL6GbdsGD9zSqAxaEHmzoOjYMNamh-kkaisFpCs9rjgIqxTXbPHdmmdY7XhELdB7xpNtcsSbfK5twnn_az91E8OYCQEtWuJ_zgqcXHBdd97L7Q876zSW1W6ReNpCtnRXMeZ5Kdw",
                                                      "n": "ro72hAecWnnsdnJZxbKohfjbkgVFxVvvJlE75jUPwYZhVA64LEAbl5SjZ6g2B2oJ3Zs0G2osnOU1XrOKQ8HakPoctnPjYgInaGiHgZWr9gbs3L0qx79AmPyQ1hgOWT65vV6a7TCk9YJCwEBic45qQ1WCwtl187ZeNJyEuyJQg24oOnm_RJMaiLKmDe0uzd8O3KZEhfPmbc91LkzS4jS48LrVzMiYwuKSHcjC8ascRhGYd4ma3rysgeelyjXeZNlDsNgLnT6nFobKOaIbEDoCd5NAjqS1zExidF7Mf0Z0ue7liMTjH-aef3gjp6Bgbj9GQGrCofQPd-bY0MmPXDc38O8502D0uDUHm9u94qV-cACCX-NdGPIY2D7jPbikLswsIf1QzgArV6HM79UvrkeJlUc6WuhyITX0FVJ4Zp06z5-6BZxUYOsMK7iIuHTKPw3U5qkuXjE6HwPNgww9fcQ00IhzvKrcsnqb0nm2_wjH4aj-vvknb4t5Ylm0d1RjH3CL0ZfExj89WnPfU1mpCtpOAjvgwwv8HL4DVw2NW5Kp-5CEdcBA3_kzOQRa5n_TK2fCunbv1TGd9uflNMBMLbOWCon5YnFVgPU5zJTsDnlEl3BtYc84BFwXDgyMpcRvKPK_2dPBbDsiIsJaakFneH0xSKmr9K7dWFW05NsWIsfbBmM"
                                                  }
                                                  """;

    protected const string GeneralPublicRsaKey = """{"kty":"RSA","n":"ro72hAecWnnsdnJZxbKohfjbkgVFxVvvJlE75jUPwYZhVA64LEAbl5SjZ6g2B2oJ3Zs0G2osnOU1XrOKQ8HakPoctnPjYgInaGiHgZWr9gbs3L0qx79AmPyQ1hgOWT65vV6a7TCk9YJCwEBic45qQ1WCwtl187ZeNJyEuyJQg24oOnm_RJMaiLKmDe0uzd8O3KZEhfPmbc91LkzS4jS48LrVzMiYwuKSHcjC8ascRhGYd4ma3rysgeelyjXeZNlDsNgLnT6nFobKOaIbEDoCd5NAjqS1zExidF7Mf0Z0ue7liMTjH-aef3gjp6Bgbj9GQGrCofQPd-bY0MmPXDc38O8502D0uDUHm9u94qV-cACCX-NdGPIY2D7jPbikLswsIf1QzgArV6HM79UvrkeJlUc6WuhyITX0FVJ4Zp06z5-6BZxUYOsMK7iIuHTKPw3U5qkuXjE6HwPNgww9fcQ00IhzvKrcsnqb0nm2_wjH4aj-vvknb4t5Ylm0d1RjH3CL0ZfExj89WnPfU1mpCtpOAjvgwwv8HL4DVw2NW5Kp-5CEdcBA3_kzOQRa5n_TK2fCunbv1TGd9uflNMBMLbOWCon5YnFVgPU5zJTsDnlEl3BtYc84BFwXDgyMpcRvKPK_2dPBbDsiIsJaakFneH0xSKmr9K7dWFW05NsWIsfbBmM","e":"AQAB","alg":"PS512"}""";
    
}
