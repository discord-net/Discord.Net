using Discord.Interactions.Builders;

namespace Discord.Interactions;

/// <summary>
///     Represents the input information for a color picker component.
/// </summary>
public class ColorPickerComponentInfo : InputComponentInfo
{
    /// <summary>
    ///     Gets the default color of this component.
    /// </summary>
    public Color? DefaultColor { get; }

    internal ColorPickerComponentInfo(ColorPickerComponentBuilder builder, ModalInfo modal)
        : base(builder, modal)
    {
        DefaultColor = builder.DefaultValue is Color color ? color : null;
    }
}
