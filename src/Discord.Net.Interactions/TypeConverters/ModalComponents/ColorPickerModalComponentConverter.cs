using System;
using System.Threading.Tasks;

namespace Discord.Interactions;

internal class ColorPickerModalComponentConverter<T> : ModalComponentTypeConverter<T>
{
    public override Task<TypeConverterResult> ReadAsync(IInteractionContext context, IComponentInteractionData option, IServiceProvider services)
    {
        if (option.Type is not ComponentType.ColorPicker)
            return Task.FromResult(TypeConverterResult.FromError(InteractionCommandError.ParseFailed, $"Cannot read {option.Type} interaction data as a color picker value."));

        if (option.ColorValue is Color color)
            return Task.FromResult(TypeConverterResult.FromSuccess(color));

        if (typeof(T) == typeof(Color?))
            return Task.FromResult(TypeConverterResult.FromSuccess(null));

        return Task.FromResult(TypeConverterResult.FromError(InteractionCommandError.ParseFailed, "The color picker interaction did not include a selected color."));
    }

    public override Task WriteAsync<TBuilder>(TBuilder builder, IDiscordInteraction interaction, InputComponentInfo component, object value)
    {
        if (builder is not ColorPickerBuilder colorPicker)
            throw new InvalidOperationException($"{nameof(ColorPickerModalComponentConverter<T>)} can only be used with {nameof(ColorPickerBuilder)} components.");

        colorPicker.WithDefaultColor(value is Color color ? color : null);

        return Task.CompletedTask;
    }
}
