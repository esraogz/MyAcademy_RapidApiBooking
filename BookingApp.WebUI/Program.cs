using BookingApp.DtoLayer.OptionSettings;
using BookingApp.BusinessLayer.Extensions;
using BookingApp.WebUI.ExceptionHandlers;
using BookingApp.BusinessLayer.Base;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddOptions<RapidApiSettings>()
                .Bind(builder.Configuration.GetSection(nameof(RapidApiSettings))) //Appsettings.json ve user secret daki RapidApi settings bilgilerini okuyup options sýnýfýmýzdaki property deðerleri ile eþleþtirir.
                .Validate((x => x.UseMockData == true || !string.IsNullOrEmpty(x.ApiKey)), "Canlý API modunda çalýþmak için User Secrets içine RapidAPI anahtarýnýzý girmelisiniz!")
                .ValidateOnStart(); //Ýlk etapta hatayý kontrol eder.


var rapidApiSettings = builder.Configuration.GetSection(nameof(RapidApiSettings)).Get<RapidApiSettings>() ?? new RapidApiSettings();
builder.Services.AddBusinessServices(rapidApiSettings);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(BaseResult<object>.Fail("Çok sýk arama yaptýnýz. Lütfen 1 dakika bekleyip tekrar deneyin."), token);
    };

    options.AddFixedWindowLimiter("hotel-policy", limiter =>
    {
        limiter.Window = TimeSpan.FromMinutes(1); // 1 dakikalýk zaman penceresi
        limiter.PermitLimit = 15;    // Dakikada en fazla 15 istek hakký
        limiter.QueueLimit = 0;      //Sýradaa beklememek için limiti aþaný hemen uyarýlmasýný saðlýyor
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler("/Home/Error");
if (!app.Environment.IsDevelopment())
{

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
