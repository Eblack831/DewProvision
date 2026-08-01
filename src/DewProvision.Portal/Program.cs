using DewProvision.Portal.Services.Providers;
using DewProvision.Portal.Services;
using DewProvision.Portal.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPortalServices(builder.Configuration);

builder.Services.AddSingleton<OnboardingRequestStore>();
builder.Services.AddSingleton<ProvisioningRuleService>();
builder.Services.AddSingleton<ProvisioningTemplateEngine>();
builder.Services.AddSingleton<HardwareRuleService>();
builder.Services.AddSingleton<SoftwareProvisioningService>();
builder.Services.AddSingleton<IAutomationProvider, ManualProvider>();
builder.Services.AddSingleton<IAutomationProvider, MicrosoftGraphProvider>();
builder.Services.AddSingleton<IAutomationProvider, HaloProvider>();
builder.Services.AddSingleton<IAutomationProvider, NinjaOneProvider>();
builder.Services.AddSingleton<IAutomationProvider, IntuneProvider>();

builder.Services.AddSingleton<ProvisioningWorkflowEngine>();
builder.Services.AddSingleton<ProvisioningTaskRunner>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UsePortalPipeline();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();






