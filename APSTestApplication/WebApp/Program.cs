using APS.DotNetSDK.Configuration;
using APS.DotNetSDK.Web;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Merchant credentials must not be committed. Resolution order:
//   1. APS_MERCHANT_CONFIG_PATH environment variable (e.g. a file mounted from a secrets manager)
//   2. MerchantSdkConfiguration.local.json (git-ignored local copy with real values)
// The committed MerchantSdkConfiguration.json is a placeholder template and is never loaded.
const string localMerchantConfigPath = "MerchantSdkConfiguration.local.json";
var merchantConfigPath = System.Environment.GetEnvironmentVariable("APS_MERCHANT_CONFIG_PATH");
if (string.IsNullOrEmpty(merchantConfigPath))
{
    if (!File.Exists(localMerchantConfigPath))
    {
        throw new InvalidOperationException(
            "No merchant configuration provided. MerchantSdkConfiguration.json is a placeholder template with no credentials. " +
            "Set APS_MERCHANT_CONFIG_PATH or create MerchantSdkConfiguration.local.json (git-ignored) with your sandbox values.");
    }

    merchantConfigPath = localMerchantConfigPath;
}
else if (!File.Exists(merchantConfigPath))
{
    throw new FileNotFoundException("APS_MERCHANT_CONFIG_PATH points to a file that does not exist.", merchantConfigPath);
}

// Apple Pay merchant certificate is read from the environment, never from source.
// Set APPLEPAY_CERT_PATH and APPLEPAY_CERT_PASSWORD to enable Apple Pay.
var applePayCertPath = System.Environment.GetEnvironmentVariable("APPLEPAY_CERT_PATH");
ApplePayConfiguration? applePayConfiguration = null;
if (!string.IsNullOrEmpty(applePayCertPath))
{
    // The SDK attaches the certificate to every account, so each one needs an ApplePay section.
    using (var merchantConfig = JsonDocument.Parse(File.ReadAllText(merchantConfigPath)))
    {
        var root = merchantConfig.RootElement;
        var accounts = new List<JsonElement>();
        if (root.TryGetProperty("SdkConfiguration", out var mainAccount)) accounts.Add(mainAccount);
        if (root.TryGetProperty("SubAccounts", out var subAccounts) && subAccounts.ValueKind == JsonValueKind.Array)
            accounts.AddRange(subAccounts.EnumerateArray());

        if (accounts.Any(account => !account.TryGetProperty("ApplePay", out var applePay) || applePay.ValueKind != JsonValueKind.Object))
        {
            throw new InvalidOperationException(
                "APPLEPAY_CERT_PATH is set but the merchant configuration has an account without an \"ApplePay\" section. " +
                "Add an ApplePay section to every account (see README), or unset APPLEPAY_CERT_PATH to run without Apple Pay.");
        }
    }

    var certificate = new X509Certificate2(applePayCertPath,
        System.Environment.GetEnvironmentVariable("APPLEPAY_CERT_PASSWORD"));
    applePayConfiguration = new ApplePayConfiguration(certificate);
}

//set in client
using ILoggerFactory factory = LoggerFactory
    .Create(builder => builder.AddConsole());

SdkConfiguration
    .Configure(merchantConfigPath,
         factory,
        applePayConfiguration);

var fingerPrintJavaScript = new HtmlProvider().GetJavaScriptForFingerPrint();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action}/{id?}",
    defaults: new { controller = "Home", action = "Index" });

app.Run();
