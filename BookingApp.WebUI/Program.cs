using BookingApp.DtoLayer.OptionSettings;
using BookingApp.BusinessLayer.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddOptions<RapidApiSettings>()
                .Bind(builder.Configuration.GetSection(nameof(RapidApiSettings))) //Appsettings.json ve user secret daki RapidApi settings bilgilerini okuyup options sýnýfýmýzdaki property deðerleri ile eþleþtirir.
                .Validate((x => x.UseMockData ==true || !string.IsNullOrEmpty(x.ApiKey)), "Canlý API modunda çalýþmak için User Secrets içine RapidAPI anahtarýnýzý girmelisiniz!")
                .ValidateOnStart(); //Ýlk etapta hatayý kontrol eder.


var rapidApiSettings = builder.Configuration.GetSection(nameof(RapidApiSettings)).Get<RapidApiSettings>() ?? new RapidApiSettings();
builder.Services.AddBusinessServices(rapidApiSettings);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
