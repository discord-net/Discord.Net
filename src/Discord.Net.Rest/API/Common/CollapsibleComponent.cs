using Discord.Rest;
using Newtonsoft.Json;
using System.Linq;

namespace Discord.API;

internal class CollapsibleComponent : IMessageComponent
{
    [JsonProperty("type")]
    public ComponentType Type { get; set; }

    [JsonProperty("id")]
    public Optional<int> Id { get; set; }

    [JsonProperty("items")]
    public CollapsibleItem[] Items { get; set; }

    public CollapsibleComponent() { }

    public CollapsibleComponent(Discord.CollapsibleComponent component)
    {
        Type = component.Type;
        Id = component.Id ?? Optional<int>.Unspecified;
        Items = component.Items.Select(item => new CollapsibleItem
        {
            Label = item.Label,
            Description = item.Description ?? Optional<string>.Unspecified,
            IsExpanded = item.IsExpanded ?? Optional<bool>.Unspecified,
            Components = item.Components.Select(x => x.ToModel()).ToArray()
        }).ToArray();
    }

    int? IMessageComponent.Id => Id.ToNullable();
    IMessageComponentBuilder IMessageComponent.ToBuilder() => null;
}
