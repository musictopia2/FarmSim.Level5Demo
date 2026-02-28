FarmSim.Images.Standard.Assets.PngImageAssets.Register();
FarmSim.Images.Country.Assets.PngImageAssets.Register();
FarmSim.Images.Tropical.Assets.PngImageAssets.Register();
CustomRouter.AppStyleName = "FarmSimWebApp";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.RegisterBlazorBeginningClasses();

mm1.Prep();

builder.Services.AddFarmSimHostedRuntime()
                .RegisterLevel10DemoFarmServices()
                .RegisterFarmSimBlazorServices<DefaultPlayerNamePresenter>()
                ;

var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();
app.MapGroup("/api/gifts")
   .MapGiftEndpoints(); //keep in demo for this version.
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
