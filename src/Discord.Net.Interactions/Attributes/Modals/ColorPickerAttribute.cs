using System;

namespace Discord.Interactions;

/// <summary>
///     Marks an <see cref="IModal"/> property as a color picker input.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class ColorPickerAttribute : ModalInputAttribute
{
    /// <inheritdoc/>
    public override ComponentType ComponentType => ComponentType.ColorPicker;

    /// <summary>
    ///     Creates a new <see cref="ColorPickerAttribute"/>.
    /// </summary>
    /// <param name="customId">Custom ID of the color picker component.</param>
    /// <param name="id">The optional identifier for the component.</param>
    public ColorPickerAttribute(string customId, int id = 0)
        : base(customId, id)
    {
    }
}
