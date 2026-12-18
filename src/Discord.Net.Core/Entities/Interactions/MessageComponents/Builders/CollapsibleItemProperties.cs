using System.Collections.Generic;

namespace Discord;

/// <summary>
///     Represents the properties used to create an item in a <see cref="CollapsibleComponent"/>.
/// </summary>
public class CollapsibleItemProperties
{
    /// <summary>
    ///     The maximum length of the item's label.
    /// </summary>
    public const int MaxLabelLength = 100;

    /// <summary>
    ///     The maximum length of the item's description.
    /// </summary>
    public const int MaxDescriptionLength = 100;

    /// <summary>
    ///     Gets or sets the item's label.
    /// </summary>
    public string Label
    {
        get;
        set
        {
            if (value is not null)
                Preconditions.AtMost(value.Length, MaxLabelLength, nameof(Label));

            field = value;
        }
    }

    /// <summary>
    ///     Gets or sets the item's description.
    /// </summary>
    public string Description
    {
        get;
        set
        {
            if (value is not null)
                Preconditions.AtMost(value.Length, MaxDescriptionLength, nameof(Description));

            field = value;
        }
    }

    /// <summary>
    ///     Gets or sets whether the item is expanded by default.
    /// </summary>
    public bool? IsExpanded { get; set; }

    /// <summary>
    ///     Gets or sets the components in this item.
    /// </summary>
    public List<IMessageComponentBuilder> Components { get; set; }

    /// <summary>
    ///     Initializes a new instance of <see cref="CollapsibleItemProperties"/>.
    /// </summary>
    public CollapsibleItemProperties() { }

    /// <summary>
    ///     Initializes a new instance of <see cref="CollapsibleItemProperties"/>.
    /// </summary>
    public CollapsibleItemProperties(string label, IEnumerable<IMessageComponentBuilder> components, string description = null, bool? isExpanded = null)
    {
        Label = label;
        Components = components is null ? null : new List<IMessageComponentBuilder>(components);
        Description = description;
        IsExpanded = isExpanded;
    }
}
