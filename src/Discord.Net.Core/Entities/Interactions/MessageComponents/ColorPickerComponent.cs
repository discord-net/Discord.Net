namespace Discord;

/// <summary>
///     Represents a color picker component.
/// </summary>
public class ColorPickerComponent : IInteractableComponent
{
    /// <inheritdoc/>
    public ComponentType Type => ComponentType.ColorPicker;

    /// <inheritdoc/>
    public int? Id { get; }

    /// <inheritdoc/>
    public string CustomId { get; }

    /// <summary>
    ///     Gets whether a color is required to submit the modal.
    /// </summary>
    public bool? IsRequired { get; }

    /// <summary>
    ///     Gets the default color.
    /// </summary>
    public Color? DefaultColor { get; }

    /// <summary>
    ///     Converts this component to a <see cref="ColorPickerBuilder"/>.
    /// </summary>
    public ColorPickerBuilder ToBuilder()
        => new(this);

    internal ColorPickerComponent(int? id, string customId, bool? isRequired, Color? defaultColor)
    {
        Id = id;
        CustomId = customId;
        IsRequired = isRequired;
        DefaultColor = defaultColor;
    }

    /// <inheritdoc/>
    IMessageComponentBuilder IMessageComponent.ToBuilder() => ToBuilder();
}
