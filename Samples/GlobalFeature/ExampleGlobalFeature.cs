using Sharedo.Core.Case.FeatureFramework;

namespace ExamplePlugin.Samples.GlobalFeature;

/// <summary>
/// A global feature with its own configuration.
///
/// Operate finds this class itself (it scans loaded plugins for feature types),
/// so there is nothing to register. The feature appears in 'Global Features'
/// (/admin/features), in the category given by 'Category'.
/// </summary>
public class ExampleGlobalFeature : IConfigurableGlobalFeatureDefinition<ExampleGlobalFeatureConfig>
{
    // Other code uses this name to find the feature (see ExampleGlobalFeatureModule.cs)
    public const string FeatureSystemName = "ExamplePlugin.GlobalFeature";

    public string SystemName => FeatureSystemName;
    public string DisplayName => "Example Global Feature";
    public string Description => "An example global feature with a message and an API key.";
    public string Category => "Plugin";
    public string Icon => "fa-cog";
    public int? Order => 0;

    // A system feature is always enabled. The Global Features page hides it,
    // unless it has a configuration widget.
    public bool IsSystem => false;

    // System names of global features that must be enabled before this one
    public string[] DependsOn => new string[0];

    // Return false to hide the feature. Operate fills 'requires' with facts about
    // the environment (for example, whether experimental features are allowed).
    public bool Available(AvailabilityContext requires) => true;

    // The id of the configuration widget (see ./_Content/GlobalFeature).
    // It must match the 'id' in exampleGlobalFeature.widget.json.
    public string ConfigurationWidgetId => "ExamplePlugin.GlobalFeature";
    public string ConfigurationWidgetTitle => "Settings";

    // The configuration to use when an admin has not saved one yet
    public ExampleGlobalFeatureConfig DefaultConfiguration => new ExampleGlobalFeatureConfig();

    // Return false when the configuration is not complete.
    // If the feature is enabled, the Global Features page then shows it with a red border.
    public bool ConfigurationValid(ExampleGlobalFeatureConfig configuration) =>
        !string.IsNullOrWhiteSpace(configuration?.Message);

    // Set this to true when the configuration holds keys, passwords or other secrets.
    // Operate then encrypts the configuration when it stores it.
    public bool Sensitive => true;

    // Set this to true when the configuration is different in each environment
    // (for example, an API key). Solution export then does not offer the feature.
    // Always set it for a feature that holds a secret: solution export writes
    // the configuration decrypted, with the secret, into the export package.
    public bool EnvironmentSpecific => true;
}
