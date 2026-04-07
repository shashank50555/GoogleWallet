using WalletDemo.Helpers;
using WalletDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// Dependency Injection
builder.Services.AddSingleton<GoogleWalletJwtHelper>();
builder.Services.AddScoped<IGoogleWalletService, GoogleWalletService>();

var app = builder.Build();

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();

    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "WalletDemo API V1");
        c.RoutePrefix = string.Empty; // <-- Makes Swagger open at root "/"
    });
}

//var stampPath = Path.Combine(app.Environment.WebRootPath, "stamps");
//StampImageGenerator.GenerateAll(stampPath);

// Configure middleware pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseStaticFiles();

app.MapControllers();

app.Run();