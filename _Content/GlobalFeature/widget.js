namespace("ExamplePlugin");

// This is the configuration WIDGET for the Example Global Feature.
//
// The Global Features page opens it in the feature's settings panel (the cog icon on
// the feature card). The panel owns the header and the Save/Close buttons.
//
// The panel controls the widget:
//   - it reads the saved configuration and gives it to the constructor as
//     'configuration.configuration'. Each property is already an observable
//     (made by ko.mapping), with a camelCase name ('message', 'apiKey'),
//   - it reads validationErrorCount() to enable/disable its Save buttons,
//   - it saves those same observables itself, so there is no save() here,
//   - it also calls load() and overrideSave() if the widget has them (not needed here).
//
// The 'id' in exampleGlobalFeature.widget.json must match both this constructor's full
// namespace path and the 'ConfigurationWidgetId' value returned by
// ExampleGlobalFeature.cs ("ExamplePlugin.GlobalFeature").
ExamplePlugin.GlobalFeature = function (element, configuration) {
    var self = this;

    // Bind the template to these observables. Change them, and the panel saves the change.
    // The model matches 'ExampleGlobalFeatureConfig.cs', so the names must line up.
    self.model = configuration.configuration;

    self.validation = {
        message: Validator.required(self, self.model.message, "Message is required")
    };

    self.validationErrorCount = ko.pureComputed(function () {
        var count = 0;
        if (self.validation.message()) count++;

        return count;
    });
};
