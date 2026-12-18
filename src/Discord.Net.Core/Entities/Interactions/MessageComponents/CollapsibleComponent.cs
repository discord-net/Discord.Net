using System.Collections.Generic;
using System.Linq;

namespace Discord;

/// <summary>
///     Represents a collapsible component containing items of nested components.
/// </summary>
public class CollapsibleComponent : INestedComponent, IMessageComponent
{
    /// <inheritdoc/>
    public ComponentType Type => ComponentType.Collapsible;

    /// <inheritdoc/>
    public int? Id { get; }

    /// <summary>
    ///     Gets the items in this collapsible component.
    /// </summary>
    public IReadOnlyCollection<CollapsibleItem> Items { get; }

    /// <inheritdoc/>
    public IReadOnlyCollection<IMessageComponent> Components { get; }

    /// <summary>
    ///     Converts a <see cref="CollapsibleComponent"/> to a <see cref="CollapsibleComponentBuilder"/>.
    /// </summary>
    public CollapsibleComponentBuilder ToBuilder()
        => new(this);

    internal CollapsibleComponent(IReadOnlyCollection<CollapsibleItem> items, int? id)
    {
        Items = items;
        Components = items.SelectMany(x => x.Components).ToArray();
        Id = id;
    }

    /// <inheritdoc/>
    IMessageComponentBuilder IMessageComponent.ToBuilder() => ToBuilder();
}
