using Microsoft.AspNetCore.Mvc;
using WalletDemo.Helpers;
using WalletDemo.Services;

namespace WalletDemo.Controllers;

[ApiController]
[Route("api/wallet")]
public class WalletController : ControllerBase
{
    private readonly IGoogleWalletService _walletService;
    private readonly GoogleWalletJwtHelper _helper;
    private readonly IConfiguration _config;

    public WalletController(
        IGoogleWalletService walletService,
        GoogleWalletJwtHelper helper,
        IConfiguration config)
    {
        _walletService = walletService;
        _helper = helper;
        _config = config;
    }

    [HttpPost("add-card")]
    public async Task<IActionResult> AddCard()
    {
        var customerId = Guid.NewGuid().ToString();

        var customerName = $"Customer-{customerId.Substring(0, 6)}";

        var saveUrl = await _walletService.AddCardAsync(
            customerId,
            customerName);

        return Ok(new
        {
            CustomerId = customerId,
            SaveUrl = saveUrl
        });
    }

    [HttpPut("update-card")]
    public async Task<IActionResult> UpdateCard([FromBody] UpdateCardRequest request)
    {
        await _walletService.UpdateCardAsync(
            request.CustomerId,
            request.CustomerName);
        return Ok(new { Message = "Card updated successfully" });
    }

    // ✅ UNCOMMENTED
    [HttpPost("add-stamp/{customerId}")]
    public async Task<IActionResult> AddStamp(string customerId)
    {
        await _walletService.AddStampAsync(customerId);
        return Ok(new { Message = "Stamp added successfully" });
    }

    // ✅ Call ONCE to push text to approved class
    [HttpPost("update-class")]
    public async Task<IActionResult> UpdateClass()
    {
        var classSuffix = _config["GoogleWallet:ClassId"];
        await _helper.UpdateLoyaltyClassAsync(classSuffix);
        return Ok(new { Message = "Class updated successfully" });
    }
}

public class AddCardRequest
{
    public string CustomerId { get; set; }
    public string CustomerName { get; set; }
}

public class UpdateCardRequest
{
    public string CustomerId { get; set; }
    public string CustomerName { get; set; }
}