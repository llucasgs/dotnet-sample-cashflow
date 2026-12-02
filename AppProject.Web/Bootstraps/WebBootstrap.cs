using System;
using System.Globalization;
using AppProject.Web.Constants;
using AppProject.Web.Options;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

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

        ConfigureLocalStorage(builder);

        ConfigureRadzen(builder);

        ConfigureAuthentication(builder);

        var host = builder.Build();

        await SetLanguageAsync(host);

        await host.RunAsync();
    }

    private static void ConfigureLocalization(WebAssemblyHostBuilder builder)
    {
        builder.Services.AddLocalization();
    }

    private static void ConfigureLocalStorage(WebAssemblyHostBuilder builder)
    {
        builder.Services.AddBlazoredLocalStorage();
    }

    private static void ConfigureRadzen(WebAssemblyHostBuilder builder)
    {
        builder.Services.AddRadzenComponents();
    }

    private static void ConfigureAuthentication(WebAssemblyHostBuilder builder)
    {
        builder.Services.AddOidcAuthentication(options =>
        {
            builder.Configuration.Bind("Auth0", options.ProviderOptions);
            options.ProviderOptions.ResponseType = "code";
            options.ProviderOptions.DefaultScopes.Add("openid");
            options.ProviderOptions.DefaultScopes.Add("profile");
            options.ProviderOptions.DefaultScopes.Add("email");
            options.ProviderOptions.DefaultScopes.Add("offline_access");

            var audience = builder.Configuration["Auth0:Audience"];

            if (string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException("Auth0:Audience configuration is missing.");
            }

            options.ProviderOptions.AdditionalProviderParameters.Add("audience", audience);
        });

        builder.Services.Configure<WebAuth0Options>(builder.Configuration.GetSection("Auth0"));
    }

    private static async Task SetLanguageAsync(WebAssemblyHost host)
    {
        var storagedLanguage = await host.Services.GetRequiredService<ILocalStorageService>()
            .GetItemAsync<string>(AppProjectConstants.LanguageLocalStorageKey);

        var culture = string.IsNullOrEmpty(storagedLanguage)
            ? new CultureInfo(AppProjectConstants.DefaultLanguage)
            : new CultureInfo(storagedLanguage);

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }
}
