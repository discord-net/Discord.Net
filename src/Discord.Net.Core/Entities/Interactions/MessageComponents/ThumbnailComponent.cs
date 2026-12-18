namespace Discord;

/// <summary>
///     Represents a thumbnail component.
/// </summary>
public class ThumbnailComponent : IMessageComponent
{
    /// <inheritdoc/>
    public ComponentType Type => ComponentType.Thumbnail;

    /// <inheritdoc/>
    public int? Id { get; }

    /// <summary>
    ///     Gets the media of the component.
    /// </summary>
    public UnfurledMediaItem Media { get; }

    /// <summary>
    ///     Gets the description of the component.
    /// </summary>
    public string Description { get; }

    /// <summary>
    ///     Gets whether the component is a spoiler.
    /// </summary>
    public bool IsSpoiler { get; }

    /// <summary>
    ///     Gets the size of the thumbnail component. <see langword="null"/> if not specified.
    /// </summary>
    public ThumbnailSize? Size { get; }

    /// <summary>
    ///     Converts a <see cref="ThumbnailComponent"/> to a <see cref="ThumbnailBuilder"/>.
    /// </summary>
    public ThumbnailBuilder ToBuilder()
        => new(this);

    internal ThumbnailComponent(int? id, UnfurledMediaItem media, string description, bool? isSpoiler, ThumbnailSize? size)
    {
        Id = id;
        Media = media;
        Description = description;
        IsSpoiler = isSpoiler ?? false;
        Size = size;
    }

    /// <inheritdoc />
    IMessageComponentBuilder IMessageComponent.ToBuilder() => ToBuilder();
}
