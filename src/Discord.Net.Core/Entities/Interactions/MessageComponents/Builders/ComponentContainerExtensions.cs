using System;
using System.Collections.Generic;
using System.Linq;

namespace Discord;

public static class ComponentContainerExtensions
{
    /// <summary>
    ///     Gets the total number of components in this and all child <see cref="IComponentContainer"/>s combined.
    /// </summary>
    public static int ComponentCount(this IComponentContainer container)
    {
        var sum = 0;
        foreach (var component in container.Components)
            sum += CountComponent(component);

        return sum;
    }

    private static int CountComponent(IMessageComponentBuilder component)
    {
        var count = 1;

        if (component is SectionBuilder { Accessory: not null })
            count++;

        if (component is IComponentContainer childContainer)
            count += childContainer.ComponentCount();

        if (component is CollapsibleComponentBuilder collapsible)
        {
            foreach (var item in collapsible.Items)
            {
                if (item?.Components is null)
                    continue;

                foreach (var child in item.Components)
                {
                    if (child is not null)
                        count += CountComponent(child);
                }
            }
        }

        return count;
    }

    /// <summary>
    ///     Adds a <see cref="TextDisplayBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithTextDisplay<BuilderT>(this BuilderT container, TextDisplayBuilder textDisplay)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(textDisplay);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="TextDisplayBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithTextDisplay<BuilderT>(this BuilderT container,
        string content,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithTextDisplay(new TextDisplayBuilder()
            .WithContent(content)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="TextDisplayBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithTextDisplay<BuilderT>(this BuilderT container,
        Action<TextDisplayBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var comp = new TextDisplayBuilder();
        options(comp);
        return container.WithTextDisplay(comp);
    }

    /// <summary>
    ///     Adds a <see cref="SectionBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSection<BuilderT>(this BuilderT container, SectionBuilder section)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(section);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="SectionBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSection<BuilderT>(this BuilderT container,
        Action<SectionBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var comp = new SectionBuilder();
        options(comp);
        return container.WithSection(comp);
    }

    /// <summary>
    ///     Adds a <see cref="SectionBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSection<BuilderT>(this BuilderT container,
        IEnumerable<TextDisplayBuilder> components,
        IMessageComponentBuilder accessory,
        bool isSpoiler = false,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithSection(new SectionBuilder()
            .WithComponents(components)
            .WithAccessory(accessory)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="MediaGalleryBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithMediaGallery<BuilderT>(this BuilderT container, MediaGalleryBuilder mediaGallery)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(mediaGallery);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="MediaGalleryBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithMediaGallery<BuilderT>(this BuilderT container,
        IEnumerable<MediaGalleryItemProperties> items,
        int? id = null) where BuilderT : class, IStaticComponentContainer
        => container.WithMediaGallery(new MediaGalleryBuilder()
            .WithItems(items)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="MediaGalleryBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithMediaGallery<BuilderT>(this BuilderT container,
        IEnumerable<string> urls,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithMediaGallery(new MediaGalleryBuilder()
            .WithItems(urls.Select(x => new MediaGalleryItemProperties(new UnfurledMediaItemProperties(x))))
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="MediaGalleryBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithMediaGallery<BuilderT>(this BuilderT container,
        Action<MediaGalleryBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var comp = new MediaGalleryBuilder();
        options(comp);
        return container.WithMediaGallery(comp);
    }

    /// <summary>
    ///     Adds a <see cref="SeparatorBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSeparator<BuilderT>(this BuilderT container, SeparatorBuilder separator)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(separator);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="SeparatorBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSeparator<BuilderT>(this BuilderT container,
        SeparatorSpacingSize spacing = SeparatorSpacingSize.Small,
        bool isDivider = true,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithSeparator(new SeparatorBuilder()
            .WithSpacing(spacing)
            .WithIsDivider(isDivider)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="SeparatorBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSeparator<BuilderT>(this BuilderT container,
        Action<SeparatorBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var comp = new SeparatorBuilder();
        options(comp);
        return container.WithSeparator(comp);
    }

    /// <summary>
    ///     Adds a <see cref="FileComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithFile<BuilderT>(this BuilderT container, FileComponentBuilder file)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(file);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="FileComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithFile<BuilderT>(this BuilderT container,
        UnfurledMediaItemProperties file,
        bool isSpoiler = false,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithFile(new FileComponentBuilder()
            .WithFile(file)
            .WithIsSpoiler(isSpoiler)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="FileComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithFile<BuilderT>(this BuilderT container,
        Action<FileComponentBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var comp = new FileComponentBuilder();
        options(comp);
        return container.WithFile(comp);
    }

    /// <summary>
    ///     Adds a <see cref="CollapsibleComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithCollapsible<BuilderT>(this BuilderT container, CollapsibleComponentBuilder collapsible)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(collapsible);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="CollapsibleComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithCollapsible<BuilderT>(this BuilderT container, Action<CollapsibleComponentBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var component = new CollapsibleComponentBuilder();
        options(component);
        return container.WithCollapsible(component);
    }

    /// <summary>
    ///     Adds a <see cref="ContainerBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithContainer<BuilderT>(this BuilderT container, ContainerBuilder containerComponent)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(containerComponent);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="ContainerBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithContainer<BuilderT>(this BuilderT container,
        IEnumerable<IMessageComponentBuilder> components,
        Color? accentColor = null,
        bool isSpoiler = false,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithContainer(new ContainerBuilder()
            .WithComponents(components)
            .WithAccentColor(accentColor)
            .WithSpoiler(isSpoiler)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="ContainerBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithContainer<BuilderT>(this BuilderT container,
        params IMessageComponentBuilder[] components)
        where BuilderT : class, IStaticComponentContainer
        => container.WithContainer(new ContainerBuilder()
            .WithComponents(components));

    /// <summary>
    ///     Adds a <see cref="ContainerBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithContainer<BuilderT>(this BuilderT container,
        Action<ContainerBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var comp = new ContainerBuilder();
        options(comp);
        return container.WithContainer(comp);
    }

    /// <summary>
    ///     Adds a <see cref="ButtonBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithButton<BuilderT>(this BuilderT container, ButtonBuilder button)
        where BuilderT : class, IInteractableComponentContainer
    {
        container.AddComponent(button);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="ButtonBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithButton<BuilderT>(this BuilderT container,
        string label = null,
        string customId = null,
        ButtonStyle style = ButtonStyle.Primary,
        IEmote emote = null,
        string url = null,
        bool disabled = false,
        ulong? skuId = null,
        int? id = null)
        where BuilderT : class, IInteractableComponentContainer
    => container.WithButton(new ButtonBuilder()
            .WithLabel(label)
            .WithStyle(style)
            .WithEmote(emote)
            .WithCustomId(customId)
            .WithUrl(url)
            .WithDisabled(disabled)
            .WithSkuId(skuId)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="ButtonBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithButton<BuilderT>(this BuilderT container,
        Action<ButtonBuilder> options)
        where BuilderT : class, IInteractableComponentContainer
    {
        var comp = new ButtonBuilder();
        options(comp);
        return container.WithButton(comp);
    }

    /// <summary>
    ///     Adds a <see cref="SelectMenuBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSelectMenu<BuilderT>(this BuilderT container, SelectMenuBuilder selectMenu)
        where BuilderT : class, IInteractableComponentContainer
    {
        container.AddComponent(selectMenu);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="SelectMenuBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSelectMenu<BuilderT>(this BuilderT container,
        string customId,
        List<SelectMenuOptionBuilder> options = null,
        string placeholder = null,
        int minValues = 1,
        int maxValues = 1,
        bool disabled = false,
        int row = 0,
        ComponentType type = ComponentType.SelectMenu,
        ChannelType[] channelTypes = null,
        SelectMenuDefaultValue[] defaultValues = null,
        int? id = null)
        where BuilderT : class, IInteractableComponentContainer
        => container.WithSelectMenu(new SelectMenuBuilder()
                .WithCustomId(customId)
                .WithOptions(options)
                .WithPlaceholder(placeholder)
                .WithMaxValues(maxValues)
                .WithMinValues(minValues)
                .WithDisabled(disabled)
                .WithType(type)
                .WithChannelTypes(channelTypes)
                .WithDefaultValues(defaultValues)
                .WithId(id));

    /// <summary>
    ///     Adds a <see cref="ButtonBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithSelectMenu<BuilderT>(this BuilderT container,
        Action<SelectMenuBuilder> options)
        where BuilderT : class, IInteractableComponentContainer
    {
        var comp = new SelectMenuBuilder();
        options(comp);
        return container.WithSelectMenu(comp);
    }

    /// <summary>
    ///     Adds a <see cref="ActionRowBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithActionRow<BuilderT>(this BuilderT container, ActionRowBuilder actionRow)
        where BuilderT : class, IStaticComponentContainer
    {
        container.AddComponent(actionRow);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="ActionRowBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithActionRow<BuilderT>(this BuilderT container,
        IEnumerable<IMessageComponentBuilder> components,
        int? id = null)
        where BuilderT : class, IStaticComponentContainer
        => container.WithActionRow(new ActionRowBuilder()
            .WithComponents(components)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="SectionBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithActionRow<BuilderT>(this BuilderT container,
        Action<ActionRowBuilder> options)
        where BuilderT : class, IStaticComponentContainer
    {
        var cont = new ActionRowBuilder();
        options(cont);
        return container.WithActionRow(cont);
    }

    /// <summary>
    ///     Adds a <see cref="FileUploadComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithFileUpload<BuilderT>(this BuilderT container, FileUploadComponentBuilder fileUpload)
        where BuilderT : class, IInteractableComponentContainer
    {
        container.AddComponent(fileUpload);
        return container;
    }

    /// <summary>
    ///     Adds a <see cref="FileUploadComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithFileUpload<BuilderT>(this BuilderT container,
        string customId,
        int? minValues = null,
        int? maxValues = null,
        bool isRequired = true,
        int? id = null)
        where BuilderT : class, IInteractableComponentContainer
        => container.WithFileUpload(new FileUploadComponentBuilder()
            .WithCustomId(customId)
            .WithMinValues(minValues)
            .WithMaxValues(maxValues)
            .WithRequired(isRequired)
            .WithId(id));

    /// <summary>
    ///     Adds a <see cref="FileUploadComponentBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithFileUpload<BuilderT>(this BuilderT container,
        Action<FileUploadComponentBuilder> options)
        where BuilderT : class, IInteractableComponentContainer
    {
        var comp = new FileUploadComponentBuilder();
        options(comp);
        return container.WithFileUpload(comp);
    }

    /// <summary>
    ///     Adds an <see cref="OverflowMenuBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithOverflowMenu<BuilderT>(this BuilderT container, OverflowMenuBuilder overflowMenu)
        where BuilderT : class, IComponentContainer
    {
        container.AddComponent(overflowMenu);
        return container;
    }

    /// <summary>
    ///     Adds an <see cref="OverflowMenuBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithOverflowMenu<BuilderT>(this BuilderT container,
        IEnumerable<OverflowMenuGroupBuilder> groups,
        int? id = null)
        where BuilderT : class, IComponentContainer
        => container.WithOverflowMenu(new OverflowMenuBuilder(groups, id));

    /// <summary>
    ///     Adds an <see cref="OverflowMenuBuilder"/> to the container.
    /// </summary>
    /// <returns>
    ///     The current container.
    /// </returns>
    public static BuilderT WithOverflowMenu<BuilderT>(this BuilderT container,
        Action<OverflowMenuBuilder> options)
        where BuilderT : class, IComponentContainer
    {
        var comp = new OverflowMenuBuilder();
        options(comp);
        return container.WithOverflowMenu(comp);
    }

    /// <summary>
    ///     Finds the first <see cref="IMessageComponentBuilder"/> in the <see cref="IComponentContainer"/>
    ///     or any of its child <see cref="IComponentContainer"/>s with matching id.
    /// </summary>
    /// <returns>
    ///     The <see cref="IMessageComponentBuilder"/> with matching id, <see langword="null"/> otherwise.
    /// </returns>
    public static IMessageComponentBuilder FindComponentById(this IComponentContainer container, int id)
        => container.FindComponentById<IMessageComponentBuilder>(id);

    /// <summary>
    ///     Finds the first <c>ComponentT</c> in the <see cref="IComponentContainer"/>
    ///     or any of its child <see cref="IComponentContainer"/>s with matching id.
    /// </summary>
    /// <returns>
    ///     The <c>ComponentT</c> with matching id, <see langword="null"/> otherwise.
    /// </returns>
    public static ComponentT FindComponentById<ComponentT>(this IComponentContainer container, int id)
        where ComponentT : class, IMessageComponentBuilder
    {
        if (container is ComponentT cmp && cmp.Id == id)
            return cmp;

        foreach (var component in container.Components)
        {
            var result = FindComponentById<ComponentT>(component, id);
            if (result is not null)
                return result;
        }

        return null;
    }

    private static ComponentT FindComponentById<ComponentT>(IMessageComponentBuilder component, int id)
        where ComponentT : class, IMessageComponentBuilder
    {
        if (component.Id == id && component is ComponentT target)
            return target;

        if (component is SectionBuilder { Accessory: { } accessory }
            && accessory.Id == id
            && accessory is ComponentT targetAccessory)
            return targetAccessory;

        if (component is IComponentContainer childContainer)
        {
            var childSearchResult = childContainer.FindComponentById<ComponentT>(id);
            if (childSearchResult is not null)
                return childSearchResult;
        }

        if (component is CollapsibleComponentBuilder collapsible)
        {
            foreach (var item in collapsible.Items)
            {
                if (item?.Components is null)
                    continue;

                foreach (var child in item.Components)
                {
                    if (child is null)
                        continue;

                    var result = FindComponentById<ComponentT>(child, id);
                    if (result is not null)
                        return result;
                }
            }
        }

        return null;
    }

    /// <summary>
    ///     Gets a <see cref="IEnumerable{T}">IEnumerable</see> containing ids of <see cref="IMessageComponentBuilder"/>
    ///     in this <see cref="IComponentContainer"/> and all child <see cref="IComponentContainer"/>s.
    /// </summary>
    public static IEnumerable<int> GetComponentIds(this IComponentContainer container)
    {
        var ids = new List<int>();
        foreach (var component in container.Components)
            AddComponentIds(component, ids);

        return ids;
    }

    private static void AddComponentIds(IMessageComponentBuilder component, List<int> ids)
    {
        if (component.Id is not null)
            ids.Add(component.Id.Value);

        if (component is SectionBuilder { Accessory.Id: not null } section)
            ids.Add(section.Accessory.Id.Value);

        if (component is IComponentContainer childContainer)
            ids.AddRange(childContainer.GetComponentIds());

        if (component is CollapsibleComponentBuilder collapsible)
        {
            foreach (var item in collapsible.Items)
            {
                if (item?.Components is null)
                    continue;

                foreach (var child in item.Components)
                {
                    if (child is not null)
                        AddComponentIds(child, ids);
                }
            }
        }
    }

    /// <summary>
    ///     Finds the first <see cref="IMessageComponent"/> in the <see cref="INestedComponent"/>
    ///     or any of its child <see cref="INestedComponent"/>s with matching id.
    /// </summary>
    /// <returns>
    ///     The <see cref="IMessageComponent"/> with matching id, <see langword="null"/> otherwise.
    /// </returns>
    public static IMessageComponent FindComponentById(this INestedComponent container, int id)
        => container.FindComponentById<IMessageComponent>(id);

    /// <summary>
    ///     Finds the first <c>ComponentT</c> in the <see cref="INestedComponent"/>
    ///     or any of its child <see cref="INestedComponent"/>s with matching id.
    /// </summary>
    /// <returns>
    ///     The <c>ComponentT</c> with matching id, <see langword="null"/> otherwise.
    /// </returns>
    public static ComponentT FindComponentById<ComponentT>(this INestedComponent container, int id)
        where ComponentT : class, IMessageComponent
    {
        if (container is ComponentT cmp && cmp.Id == id)
            return cmp;

        return container.Components.FindComponentById<ComponentT>(id);
    }

    /// <summary>
    ///     Finds the first <c>ComponentT</c> in the <see cref="IEnumerable{IMessageComponent}"/>
    ///     or any of its child <see cref="INestedComponent"/>s with matching id.
    /// </summary>
    /// <returns>
    ///     The <c>ComponentT</c> with matching id, <see langword="null"/> otherwise.
    /// </returns>
    public static ComponentT FindComponentById<ComponentT>(this IEnumerable<IMessageComponent> components, int id)
        where ComponentT : class, IMessageComponent
    {
        foreach (var component in components)
        {
            if (component.Id == id && component is ComponentT target)
                return target;

            if (component is SectionComponent section
                && section.Accessory.Id == id
                && section.Accessory is ComponentT targetAccessory)
                return targetAccessory;

            if (component is INestedComponent childContainer)
            {
                var childSearchResult = childContainer.FindComponentById<ComponentT>(id);
                if (childSearchResult is not null)
                    return childSearchResult;
            }
        }

        return null;
    }

    /// <summary>
    ///     Finds the first <see cref="IMessageComponent"/> in the <see cref="IEnumerable{IMessageComponent}"/>
    ///     or any of its child <see cref="INestedComponent"/>s with matching id.
    /// </summary>
    /// <returns>
    ///     The <see cref="IMessageComponent"/> with matching id, <see langword="null"/> otherwise.
    /// </returns>
    public static IMessageComponent FindComponentById(this IEnumerable<IMessageComponent> components, int id)
        => components.FindComponentById<IMessageComponent>(id);
}
