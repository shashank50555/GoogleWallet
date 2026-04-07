using Google.Apis.Walletobjects.v1.Data;
using WalletDemo.Helpers;

namespace WalletDemo.Services;

public class GoogleWalletService : IGoogleWalletService
{
    private readonly GoogleWalletJwtHelper _helper;
    private readonly IConfiguration _config;

    public GoogleWalletService(GoogleWalletJwtHelper helper, IConfiguration config)
    {
        _helper = helper;
        _config = config;
    }

    // =====================================================
    // ADD CARD
    // =====================================================
    public async Task<string> AddCardAsync(string customerId, string customerName)
    {
        var classSuffix = _config["GoogleWallet:ClassId"];

        // ✅ Same class for ALL customers
        var classId = await _helper.EnsureLoyaltyClassExistsAsync(classSuffix);

        // ✅ customerId is the objectSuffix — IssuerId added inside GenerateSaveUrl
        return _helper.GenerateSaveUrl(
            customerId,
            classId,
            customerId,
            customerName);
    }

    // =====================================================
    // UPDATE CARD
    // =====================================================
    public async Task UpdateCardAsync(string customerId, string customerName)
    {
        var service = _helper.Service;
        var issuerId = _config["GoogleWallet:IssuerId"];
        var objectId = $"{issuerId}.{customerId}";

        var existing = await service.Loyaltyobject.Get(objectId).ExecuteAsync();
        existing.AccountName = customerName;

        await service.Loyaltyobject.Patch(existing, objectId).ExecuteAsync();
    }

    // =====================================================
    // ADD STAMP
    // =====================================================
    public async Task AddStampAsync(string customerId)
    {
        var service = _helper.Service;
        var issuerId = _config["GoogleWallet:IssuerId"];
        var objectId = $"{issuerId}.{customerId}";

        var existing = await service.Loyaltyobject.Get(objectId).ExecuteAsync();

        int currentStamps = existing.LoyaltyPoints?.Balance?.Int__ ?? 0;
        int newStamps = currentStamps + 1;
        if (newStamps > 10) newStamps = 0;

        existing.LoyaltyPoints = new LoyaltyPoints
        {
            Label = "Stamps",
            Balance = new LoyaltyPointsBalance { Int__ = newStamps }
        };

        await service.Loyaltyobject.Patch(existing, objectId).ExecuteAsync();
    }

    public Task CreateObjectIfNotExists(string objectId, string classId, string accountId, string accountName)
    {
        throw new NotImplementedException();
    }
}