using Microsoft.AspNetCore.Localization;

// Fully qualified: the project root namespace is also "WebApplication"
var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(args);

// 1. Register Razor Pages + view localization
builder.Services
    .AddRazorPages()
    .AddViewLocalization();

// 2. Tell the localizers where the .resx files live
builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

// 3. Configure the default and supported cultures
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var cultures = new[] { "en-US", "de-DE", "ja-JP" };
    options.SetDefaultCulture("en-US");
    options.AddSupportedCultures(cultures);
    options.AddSupportedUICultures(cultures);
    options.FallBackToParentUICultures = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.MapStaticAssets();

app.UseRequestLocalization();

app.UseRouting();
app.UseAuthorization();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
