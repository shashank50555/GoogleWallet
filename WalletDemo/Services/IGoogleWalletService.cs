namespace WalletDemo.Services;

public interface IGoogleWalletService
{
    Task<string> AddCardAsync(string customerId, string customerName);
    Task UpdateCardAsync(string customerId, string customerName);
    Task AddStampAsync(string customerId);
    Task CreateObjectIfNotExists(string objectId, string classId, string accountId, string accountName);
}