using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Walletobjects.v1;
using Google.Apis.Walletobjects.v1.Data;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WalletDemo.Helpers;

public class GoogleWalletJwtHelper
{
    private readonly WalletobjectsService _service;
    private readonly IConfiguration _config;
    private readonly GoogleCredential _credential;

    public GoogleWalletJwtHelper(IConfiguration config, IWebHostEnvironment env)
    {
        _config = config;

        var keyPath = Path.Combine(
            env.ContentRootPath,
            _config["GoogleWallet:KeyFileName"]);

        using var stream = new FileStream(keyPath, FileMode.Open, FileAccess.Read);

        _credential = GoogleCredential
            .FromStream(stream)
            .CreateScoped(WalletobjectsService.Scope.WalletObjectIssuer);

        _service = new WalletobjectsService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = _credential,
            ApplicationName = "WalletDemo"
        });
    }

    public WalletobjectsService Service => _service;
    public string IssuerId => _config["GoogleWallet:IssuerId"];
    public string ServiceAccountEmail => _config["GoogleWallet:ServiceAccountEmail"];

    // =====================================================
    // ENSURE CLASS EXISTS
    // =====================================================
    public async Task<string> EnsureLoyaltyClassExistsAsync(string classSuffix)
    {
        string classId = $"{IssuerId}.{classSuffix}";

        try
        {
            await _service.Loyaltyclass.Get(classId).ExecuteAsync();
            return classId;
        }
        catch (Google.GoogleApiException ex)
        {
            if (ex.HttpStatusCode != System.Net.HttpStatusCode.NotFound)
                throw;
        }

        var loyaltyClass = BuildLoyaltyClass(classId);
        await _service.Loyaltyclass.Insert(loyaltyClass).ExecuteAsync();
        return classId;
    }

    // =====================================================
    // UPDATE EXISTING CLASS
    // =====================================================
    public async Task UpdateLoyaltyClassAsync(string classSuffix)
    {
        string classId = $"{IssuerId}.{classSuffix}";
        var existing = await _service.Loyaltyclass.Get(classId).ExecuteAsync();

        existing.TextModulesData = new List<TextModuleData>
        {
            new TextModuleData
            {
                Id = "front_rewards_info",
                Header = "How to Earn Rewards",
                Body = "Scan QR at checkout to earn 1 stamp. Collect 10 stamps for a FREE ATV ride!"
            },
            new TextModuleData
            {
                Id = "front_valid_at",
                Header = "Valid At",
                Body = "All LoyaltyNest ATV Locations"
            },
            new TextModuleData
            {
                Id = "front_support",
                Header = "Support",
                Body = "Visit www.cfcs.co.in for help"
            }
        };

        await _service.Loyaltyclass.Patch(existing, classId).ExecuteAsync();
    }

    // =====================================================
    // CLASS BUILDER
    // =====================================================
    private LoyaltyClass BuildLoyaltyClass(string classId)
    {
        return new LoyaltyClass
        {
            Id = classId,
            IssuerName = "LoyaltyNest",
            ProgramName = "RewardProgram",
            ReviewStatus = "UNDER_REVIEW",

            CountryCode = "IN",
            HexBackgroundColor = "#1D4ED8",
            MultipleDevicesAndHoldersAllowedStatus = "MULTIPLE_HOLDERS",

            // ✅ Correct Rewards Tier Setup
            RewardsTierLabel = "Available Rewards",


            ProgramLogo = new Image
            {
                SourceUri = new ImageUri
                {
                    Uri = "https://www.cfcs.co.in/assets/img/product/loyality/LoyaltyNest_Logo.svg"
                }
            },

            HeroImage = new Image
            {
                SourceUri = new ImageUri
                {
                    Uri = "https://res.cloudinary.com/dxiq5tmfm/image/upload/v1775300681/Gemini_Generated_Image_2swtcg2swtcg2swt_qbg5ua.png"
                }
            },

            TextModulesData = new List<TextModuleData>
        {
            new TextModuleData
            {
                Id = "front_rewards_info",
                Header = "How to Earn Rewards",
                Body = "Scan QR at checkout to earn 1 stamp. Collect 10 stamps for a FREE ATV ride!"
            }
        }
        };
    }

    // =====================================================
    // GENERATE SAVE URL — QR FIXED
    // =====================================================
    public string GenerateSaveUrl(
    string objectSuffix,
    string classId,
    string accountId,
    string accountName,
    int currentStamps = 0)
    {
        string objectId = $"{IssuerId}.{objectSuffix}";

        var serviceAccountCredential =
            _credential.UnderlyingCredential as ServiceAccountCredential;

        RSA rsa = serviceAccountCredential.Key;
        var securityKey = new RsaSecurityKey(rsa);
        var signingCredentials =
            new SigningCredentials(securityKey, SecurityAlgorithms.RsaSha256);

        var now = DateTimeOffset.UtcNow;

        // ✅ Reward Message Logic (Right Side)
        string rewardMessage =
            currentStamps >= 10
            ? "🎉 1 Free ATV Ride Available"
            : "Collect 10 stamps for Free Ride";

        var loyaltyObject = new Dictionary<string, object>
    {
        { "id", objectId },
        { "classId", classId },
        { "state", "ACTIVE" },
        { "accountId", accountId },
        { "accountName", accountName },

        // QR
        {
            "barcode", new Dictionary<string, object>
            {
                { "type", "QR_CODE" },
                { "value", accountId },
                { "alternateText", accountId }
            }
        },

        // Hero Image
        //{
        //    "heroImage", new Dictionary<string, object>
        //    {
        //        {
        //            "sourceUri", new Dictionary<string, object>
        //            {
        //                { "uri", "https://res.cloudinary.com/dxiq5tmfm/image/upload/v1775278516/Loyalty_rewards_for_adventurous_riders_cr68f2.png" }
        //            }
        //        }
        //    }
        //},

        // Stamp Counter
        {
            "loyaltyPoints", new Dictionary<string, object>
            {
                { "label", "Stamps until the reward" },
                {
                    "balance", new Dictionary<string, object>
                    {
                        { "int", currentStamps }
                    }
                }
            }
        },

        // ✅ THIS CONTROLS RIGHT SIDE "AVAILABLE REWARDS"
                   {
                        "rewardsTier", new Dictionary<string, object>
                        {
                            {
                                "tier", new Dictionary<string, object>
                                {
                                    {
                                        "defaultValue", new Dictionary<string, object>
                                        {
                                            { "language", "en-US" },
                                            { "value", "TEST REWARD RIGHT SIDE" }
                                        }
                                    }
                                }
                            }
                        }

                    }
    };

        var payload = new JwtPayload
    {
        { "iss", ServiceAccountEmail },
        { "aud", "google" },
        { "typ", "savetowallet" },
        { "iat", now.ToUnixTimeSeconds() },
        {
            "payload",
            new Dictionary<string, object>
            {
                { "loyaltyObjects", new[] { loyaltyObject } }
            }
        }
    };

        var header = new JwtHeader(signingCredentials);
        var token = new JwtSecurityToken(header, payload);
        var handler = new JwtSecurityTokenHandler();
        var signedJwt = handler.WriteToken(token);

        return $"https://pay.google.com/gp/v/save/{signedJwt}";
    }


    public async Task InsertLoyaltyObjectAsync(
    string objectId,
    string classId,
    string accountId,
    string accountName,
    int currentStamps)
    {
        // 1️⃣ Create JSON body manually
        var body = new
        {
            id = objectId,
            classId = classId,
            state = "ACTIVE",
            accountId = accountId,
            accountName = accountName,

            barcode = new
            {
                type = "QR_CODE",
                value = accountId
            },

            loyaltyPoints = new
            {
                label = "Stamps",
                balance = new
                {
                    @int = currentStamps
                }
            },

            rewardsTier = new
            {
                tier = new
                {
                    defaultValue = new
                    {
                        language = "en-US",
                        value = "Available Reward"
                    }
                }
            }
        };

        // 2️⃣ Load service account
        var credential = GoogleCredential
            .FromFile("service-account.json") // path to your json
            .CreateScoped("https://www.googleapis.com/auth/wallet_object.issuer");

        // 3️⃣ Get OAuth access token
        var accessToken = await credential
            .UnderlyingCredential
            .GetAccessTokenForRequestAsync();

        // 4️⃣ Call REST API
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await httpClient.PostAsync(
            "https://walletobjects.googleapis.com/walletobjects/v1/loyaltyObject",
            content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }
    }


}