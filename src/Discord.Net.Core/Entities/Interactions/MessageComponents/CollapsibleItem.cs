using System.Collections.Generic;

namespace Discord;

/// <summary>
///     Represents an item in a <see cref="CollapsibleComponent"/>.
/// </summary>
public class CollapsibleItem
{
    /// <summary>
    ///     Gets the item's label.
    /// </summary>
    public string Label { get; }

    /// <summary>
    ///     Gets the item's description.
    /// </summary>
    public string Description { get; }

    /// <summary>
    ///     Gets whether the item is expanded by default.
    /// </summary>
    public bool? IsExpanded { get; }

    /// <summary>
    ///     Gets the components in this item.
    /// </summary>
    public IReadOnlyCollection<IMessageComponent> Components { get; }

    internal CollapsibleItem(string label, string description, bool? isExpanded, IReadOnlyCollection<IMessageComponent> components)
    {
        Label = label;
        Description = description;
        IsExpanded = isExpanded;
        Components = components;
    }
}
