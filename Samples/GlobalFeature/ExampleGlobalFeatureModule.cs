using Nancy;
using Sharedo.Core.Case.FeatureFramework;
using Sharedo.Core.Security;

namespace ExamplePlugin.Samples.GlobalFeature;

/// <summary>
/// Shows how other code in a plugin reads the feature's configuration.
/// GET /api/plugin/exampleplugin/global-feature
///
/// The same call works in a service, a provider or a workflow action:
/// inject IFeatureFrameworkService and ask it for the configuration.
/// </summary>
public class ExampleGlobalFeatureModule : NancyModule
{
    public ExampleGlobalFeatureModule(IFeatureFrameworkService featureFramework)
        : base("/api/plugin/exampleplugin")
    {
        // Only signed-in users can call this endpoint
        this.RequiresSharedoAuthentication();

        Get["/global-feature"] = _ =>
        {
            // Use IsGlobalFeatureEnabled to check that the feature is on. It also applies
            // IsSystem and Available(). 'feature.Enabled' below is only the admin's 'Enabled' checkbox.
            var enabled = featureFramework.IsGlobalFeatureEnabled(ExampleGlobalFeature.FeatureSystemName);

            var feature = featureFramework.GetFeatureConfiguration<ExampleGlobalFeatureConfig>(
                new FeatureFrameworkConfigurationContext { FeatureSystemName = ExampleGlobalFeature.FeatureSystemName });

            // If no configuration is saved yet, 'feature.Configuration' is the DefaultConfiguration.
            // On the server, 'ApiKey' has its real value: use it to call the third party.
            // Do not send the key back to the browser.
            return Response.AsJson(new
            {
                enabled,
                configurationValid = feature.ConfigurationValid,
                message = feature.Configuration.Message,
                apiKeyIsSet = !string.IsNullOrEmpty(feature.Configuration.ApiKey),
            });
        };
    }
}
