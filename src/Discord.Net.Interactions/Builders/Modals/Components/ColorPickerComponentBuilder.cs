namespace Discord.Interactions.Builders;

/// <summary>
///     Represents a builder for creating <see cref="ColorPickerComponentInfo"/>.
/// </summary>
public class ColorPickerComponentBuilder : InputComponentBuilder<ColorPickerComponentInfo, ColorPickerComponentBuilder>
{
    protected override ColorPickerComponentBuilder Instance => this;

    internal ColorPickerComponentBuilder(ModalBuilder modal) : base(modal)
    {
        IsRequired = false;
    }

    internal override ColorPickerComponentInfo Build(ModalInfo modal) => new(this, modal);
}
