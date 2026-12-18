namespace Discord;

/// <summary>
///     Represents a builder used to create a <see cref="ColorPickerComponent"/>.
/// </summary>
public class ColorPickerBuilder : IInteractableComponentBuilder
{
    /// <inheritdoc/>
    public ComponentType Type => ComponentType.ColorPicker;

    /// <inheritdoc/>
    public int? Id { get; set; }

    /// <summary>
    ///     Gets or sets the custom id of this component.
    /// </summary>
    public string CustomId
    {
        get;
        set
        {
            if (value is not null)
            {
                Preconditions.AtLeast(value.Length, 1, nameof(CustomId));
                Preconditions.AtMost(value.Length, ModalComponentBuilder.MaxCustomIdLength, nameof(CustomId));
            }

            field = value;
        }
    }

    /// <summary>
    ///     Gets or sets whether a color is required to submit the modal.
    /// </summary>
    public bool? IsRequired { get; set; }

    /// <summary>
    ///     Gets or sets the default color.
    /// </summary>
    public Color? DefaultColor { get; set; }

    /// <summary>
    ///     Initializes a new instance of <see cref="ColorPickerBuilder"/>.
    /// </summary>
    public ColorPickerBuilder() { }

    /// <summary>
    ///     Initializes a new instance of <see cref="ColorPickerBuilder"/>.
    /// </summary>
    public ColorPickerBuilder(string customId, Color? defaultColor = null, bool? isRequired = null, int? id = null)
    {
        CustomId = customId;
        DefaultColor = defaultColor;
        IsRequired = isRequired;
        Id = id;
    }

    /// <summary>
    ///     Initializes a new instance of <see cref="ColorPickerBuilder"/> from an existing component.
    /// </summary>
    public ColorPickerBuilder(ColorPickerComponent component)
    {
        CustomId = component.CustomId;
        DefaultColor = component.DefaultColor;
        IsRequired = component.IsRequired;
        Id = component.Id;
    }

    /// <summary>
    ///     Sets the custom id of this component.
    /// </summary>
    public ColorPickerBuilder WithCustomId(string customId)
    {
        CustomId = customId;
        return this;
    }

    /// <summary>
    ///     Sets whether a color is required to submit the modal.
    /// </summary>
    public ColorPickerBuilder WithRequired(bool? isRequired)
    {
        IsRequired = isRequired;
        return this;
    }

    /// <summary>
    ///     Sets the default color.
    /// </summary>
    public ColorPickerBuilder WithDefaultColor(Color? color)
    {
        DefaultColor = color;
        return this;
    }

    /// <inheritdoc cref="IMessageComponentBuilder.Build"/>
    public ColorPickerComponent Build()
    {
        Preconditions.NotNullOrWhitespace(CustomId, nameof(CustomId));

        return new ColorPickerComponent(Id, CustomId, IsRequired, DefaultColor);
    }

    /// <inheritdoc/>
    IMessageComponent IMessageComponentBuilder.Build() => Build();
}
