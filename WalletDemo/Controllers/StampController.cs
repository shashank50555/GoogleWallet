using Google.Apis.Walletobjects.v1.Data;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using WalletDemo.Helpers;

[ApiController]
[Route("api/[controller]")]
public class StampController : ControllerBase
{

    private readonly GoogleWalletJwtHelper _walletHelper;

    public StampController(GoogleWalletJwtHelper walletHelper)
    {
        _walletHelper = walletHelper;
    }

    // Simulated database (replace with real DB)
    private static Dictionary<string, int> UserStamps = new();

    // --------------------------------------------
    // HERO IMAGE ENDPOINT (Google Wallet will use this URL)
    // --------------------------------------------
    [HttpGet("hero/{userId}")]
    public IActionResult GenerateHeroImage(string userId)
    {
        int totalStamps = 10;
        int stampCount = UserStamps.ContainsKey(userId)
            ? UserStamps[userId]
            : 0;

        int width = 1032;   // Google Wallet recommended
        int height = 336;

        using Bitmap bitmap = new Bitmap(width, height);
        using Graphics graphics = Graphics.FromImage(bitmap);

        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Background
        Color backgroundColor = Color.FromArgb(125, 80, 40);
        graphics.Clear(backgroundColor);

        int circleDiameter = 80;
        int spacing = 20;
        int totalWidth = (circleDiameter * totalStamps) + (spacing * (totalStamps - 1));
        int startX = (width - totalWidth) / 2;
        int y = 60;

        for (int i = 0; i < totalStamps; i++)
        {
            int x = startX + i * (circleDiameter + spacing);
            Rectangle rect = new Rectangle(x, y, circleDiameter, circleDiameter);

            if (i < stampCount)
                graphics.FillEllipse(Brushes.Gold, rect);
            else
                graphics.FillEllipse(Brushes.LightGray, rect);

            graphics.DrawEllipse(new Pen(Color.Black, 3), rect);
        }

        // Draw Text
        string text = $"{stampCount} / {totalStamps} Stamps";

        using Font font = new Font("Arial", 36, FontStyle.Bold);
        SizeF textSize = graphics.MeasureString(text, font);

        float textX = (width - textSize.Width) / 2;
        float textY = 200;

        graphics.DrawString(text, font, Brushes.White, textX, textY);

        using MemoryStream ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Png);

        return File(ms.ToArray(), "image/png");
    }

    // --------------------------------------------
    // QR SCAN ENDPOINT
    // --------------------------------------------
    [HttpGet("scan/{userId}")]
    public async Task<IActionResult> Scan(string userId)
    {
        // 1️⃣ Increase stamp count
        if (!UserStamps.ContainsKey(userId))
            UserStamps[userId] = 0;

        if (UserStamps[userId] < 10)
            UserStamps[userId]++;

        int newStampCount = UserStamps[userId];

        // 2️⃣ Build objectId
        string objectId = $"{_walletHelper.IssuerId}.{userId}";

        // 3️⃣ PATCH loyalty object to force Wallet refresh
        var updateObject = new LoyaltyObject
        {
            LoyaltyPoints = new LoyaltyPoints
            {
                Balance = new LoyaltyPointsBalance
                {
                    Int__ = newStampCount
                }
            }
        };

        await _walletHelper.Service.Loyaltyobject
            .Patch(updateObject, objectId)
            .ExecuteAsync();

        return Ok(new
        {
            message = "Stamp added",
            stamps = newStampCount
        });
    }
}