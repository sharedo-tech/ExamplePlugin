# Global Feature

This is a working sample of a global feature with its own configuration.

Use a global feature for settings that apply to the whole system, for example the URL and API key of a third-party service. An admin changes the settings in 'Global Features'. You do not need to change `web.config`, app settings or environment variables.

For what global features are, see [Understanding Global Features](https://help.sharedo.co.uk/en_US/global-features/understanding-global-features).

# Files

| File  | Purpose  |
|---|---|
| `ExampleGlobalFeature.cs`  | The feature definition. Operate finds it in the plugin, so you do not register it |
| `ExampleGlobalFeatureConfig.cs`  | The model of the configuration: a `Message` and a secret `ApiKey` |
| `ExampleGlobalFeatureModule.cs`  | An endpoint that reads the configuration. It shows how other plugin code gets the settings |
| `./_Content/GlobalFeature/exampleGlobalFeature.widget.json`  | Registers the configuration widget. Its `id` (`ExamplePlugin.GlobalFeature`) must match the feature's `ConfigurationWidgetId` |
| `./_Content/GlobalFeature/widget.js`  | The configuration widget view model (`validationErrorCount`) |
| `./_Content/GlobalFeature/widget.html`  | The configuration widget template (the `Message` and `API key` fields) |

# The Feature Contract (`IConfigurableGlobalFeatureDefinition<T>`)

| Member | Purpose |
|---|---|
| `SystemName` | The name that other code uses to find the feature |
| `DisplayName` / `Description` / `Icon` / `Category` | What the feature card shows on the 'Global Features' page |
| `IsSystem` | `true`: the feature is always enabled. The page hides it, unless it has a configuration widget |
| `DependsOn` | System names of global features that this feature needs |
| `Available(requires)` | Return `false` to hide the feature |
| `ConfigurationWidgetId` / `ConfigurationWidgetTitle` | The configuration widget, and the title above it |
| `DefaultConfiguration` | The configuration to use before an admin saves one |
| `ConfigurationValid(config)` | Return `false` when the configuration is not complete. An enabled feature then has a red border |
| `Sensitive` | `true`: Operate encrypts the configuration when it stores it. Use this for keys and passwords |
| `EnvironmentSpecific` | `true`: solution export does not offer the feature. Its enabled state and configuration stay in each environment. Use this for values that are different in each environment |

# Keep A Secret In The Configuration

To keep a key or password in a feature:

1. Set `Sensitive` to `true` on the feature. Operate encrypts the stored configuration.
2. Put `[SensitiveFeatureConfiguration]` on the property. The normal configuration API (`GET /api/featureFramework/{feature}/configuration`) then returns `null` for it. Only an admin can get the value, through the `/configuration/edit` API that the settings panel uses.
3. Set `EnvironmentSpecific` to `true` on the feature. If you do not, solution export puts the decrypted configuration, with the key, in the export package.
4. Read the value on the server (see `ExampleGlobalFeatureModule.cs`). `GetFeatureConfiguration` on the server returns the real value.
5. Do not send the value back to the browser.

# The Configuration Widget

The settings panel (it opens from the cog icon) controls the widget. This is not the same as the [Address Finder](../AddressFinder/) widget:

- The panel gives the saved configuration to the constructor as `configuration.configuration`. Each property is an observable, with a camelCase name (`message`, `apiKey`).
- The panel reads `validationErrorCount()` to enable or disable its Save buttons.
- The panel saves the observables itself, so the widget needs no `save()`.
- The panel also calls `load()` and `overrideSave()` if the widget has them. This sample does not need them.

Bind the fields with `textInput`, not `value`. With `value`, the model changes only when the field loses focus, so the Save buttons do not change while the admin types.

# How To Set Up The Feature

The feature appears in 'Global Features' (`/admin/features`), in the 'Plugin' category.

1. Select 'Enabled' on the 'Example Global Feature' card.

   The feature has no configuration yet, so the card has a red border:

   ![Enabled feature card with a red border](images/FeatureNotConfigured.png)

2. Operate opens the settings panel, because the configuration is not valid. You can also open it with the cog icon on the card.

   The Save buttons stay disabled until you enter a message:

   ![Configuration widget with an empty Message field and disabled Save buttons](images/SettingsMessageRequired.png)

3. Enter a message and an API key, then click 'Save & Close'.

   ![Configuration widget with a message, an API key shown as dots, and enabled Save buttons](images/SettingsComplete.png)

# How To Use The Configuration

Call the sample endpoint as a signed-in user, for example from the browser console on any Operate page:

```javascript
$ajax.get("/api/plugin/exampleplugin/global-feature", {}, function (r) { console.log(r); });
```

The endpoint returns the configuration that you saved. It says whether the API key is set, but it does not return the key:

```json
{
  "enabled": true,
  "configurationValid": true,
  "message": "Hello from the example feature",
  "apiKeyIsSet": true
}
```

Until an admin enables the feature, `enabled` is `false`. Until an admin saves a configuration, the values come from `DefaultConfiguration`.
