using System;
using System.Globalization;
using AppProject.Web.Constants;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace AppProject.Web.Bootstraps;

public static class WebBootstrap
{
    public static async Task ConfigureAndRunAsync(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

        ConfigureLocalization(builder);

        var host = builder.Build();

        await SetLanguageAsync(host);

        await host.RunAsync();
    }

    private static void ConfigureLocalization(WebAssemblyHostBuilder builder)
    {
        builder.Services.AddLocalization();
    }

    private static Task SetLanguageAsync(WebAssemblyHost host)
    {
        var culture = new CultureInfo(AppProjectConstants.DefaultLanguage);

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        return Task.CompletedTask;
    }
}
