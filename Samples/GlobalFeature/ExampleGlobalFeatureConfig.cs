using Sharedo.Core.Case.FeatureFramework;

namespace ExamplePlugin.Samples.GlobalFeature;

/// <summary>
/// The configuration that an admin saves for the feature.
/// Operate stores it as JSON with camelCase names ('message', 'apiKey'),
/// which is what the configuration widget uses (see ./_Content/GlobalFeature/widget.js).
/// </summary>
public class ExampleGlobalFeatureConfig
{
    public string Message { get; set; }

    // A secret. The normal configuration API returns it as null.
    // So the browser of a user who is not an admin never gets it.
    // GetFeatureConfiguration on the server returns the real value.
    [SensitiveFeatureConfiguration]
    public string ApiKey { get; set; }
}
