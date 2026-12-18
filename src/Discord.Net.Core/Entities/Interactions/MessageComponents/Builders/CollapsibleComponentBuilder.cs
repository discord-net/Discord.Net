using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;

namespace Discord;

[DebuggerDisplay(@"{DebuggerDisplay,nq}")]
public class CollapsibleComponentBuilder : IMessageComponentBuilder
{
    /// <summary>
    ///     Gets the maximum number of items that can be added to a collapsible component.
    /// </summary>
    public const int MaxItems = 10;

    /// <summary>
    ///     Gets the component types supported inside a collapsible item.
    /// </summary>
    public static ImmutableArray<ComponentType> SupportedComponentTypes { get; } =
    [
        ComponentType.ActionRow,
        ComponentType.Section,
        ComponentType.TextDisplay,
        ComponentType.MediaGallery,
        ComponentType.File,
        ComponentType.Separator,
    ];

    /// <inheritdoc/>
    public ComponentType Type => ComponentType.Collapsible;

    /// <inheritdoc/>
    public int? Id { get; set; }

    /// <summary>
    ///     Gets or sets the items in this collapsible component.
    /// </summary>
    public List<CollapsibleItemProperties> Items
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value), $"{nameof(Items)} cannot be null.");
    } = [];

    /// <summary>
    ///     Initializes a new instance of <see cref="CollapsibleComponentBuilder"/>.
    /// </summary>
    public CollapsibleComponentBuilder() { }

    /// <summary>
    ///     Initializes a new instance of <see cref="CollapsibleComponentBuilder"/>.
    /// </summary>
    public CollapsibleComponentBuilder(params IEnumerable<CollapsibleItemProperties> items)
    {
        Items = items?.ToList();
    }

    /// <summary>
    ///     Initializes a new instance of <see cref="CollapsibleComponentBuilder"/> from an existing component.
    /// </summary>
    public CollapsibleComponentBuilder(CollapsibleComponent component)
    {
        Items = component.Items.Select(item => new CollapsibleItemProperties(
            item.Label,
            item.Components.Select(x => x.ToBuilder()),
            item.Description,
            item.IsExpanded)).ToList();
        Id = component.Id;
    }

    /// <summary>
    ///     Adds an item to this collapsible component.
    /// </summary>
    public CollapsibleComponentBuilder AddItem(CollapsibleItemProperties item)
    {
        Items.Add(item);
        return this;
    }

    /// <summary>
    ///     Adds an item to this collapsible component.
    /// </summary>
    public CollapsibleComponentBuilder AddItem(string label, IEnumerable<IMessageComponentBuilder> components, string description = null, bool? isExpanded = null)
        => AddItem(new CollapsibleItemProperties(label, components, description, isExpanded));

    /// <summary>
    ///     Sets the items in this collapsible component.
    /// </summary>
    public CollapsibleComponentBuilder WithItems(IEnumerable<CollapsibleItemProperties> items)
    {
        Items = items.ToList();
        return this;
    }

    /// <inheritdoc cref="IMessageComponentBuilder.Build"/>
    public CollapsibleComponent Build()
    {
        if (Items.Count is 0 or > MaxItems)
            throw new ArgumentOutOfRangeException(nameof(Items), $"Collapsible component items count must be in range [1, {MaxItems}].");

        var items = new List<CollapsibleItem>(Items.Count);
        foreach (var item in Items)
        {
            if (item is null)
                throw new InvalidOperationException("Collapsible items cannot be null.");

            if (string.IsNullOrWhiteSpace(item.Label))
                throw new InvalidOperationException("Collapsible item label must be set.");

            Preconditions.AtMost(item.Label.Length, CollapsibleItemProperties.MaxLabelLength, nameof(item.Label));
            Preconditions.AtMost(item.Description?.Length ?? 0, CollapsibleItemProperties.MaxDescriptionLength, nameof(item.Description));

            if (item.Components is null || item.Components.Count == 0)
                throw new InvalidOperationException("A collapsible item must contain at least one component.");

            if (item.Components.Any(x => x is null))
                throw new InvalidOperationException("Collapsible item components cannot be null.");

            if (item.Components.Any(x => !SupportedComponentTypes.Contains(x.Type)))
                throw new InvalidOperationException($"Collapsible items only support components of types: {string.Join(", ", SupportedComponentTypes)}");

            items.Add(new CollapsibleItem(item.Label, item.Description, item.IsExpanded,
                item.Components.Select(x => x.Build()).ToImmutableArray()));
        }

        return new CollapsibleComponent(items.ToImmutableArray(), Id);
    }

    /// <inheritdoc/>
    IMessageComponent IMessageComponentBuilder.Build() => Build();

    private string DebuggerDisplay => $"{nameof(CollapsibleComponentBuilder)}: {Items.Count} items.";
}
