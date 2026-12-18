using Newtonsoft.Json;

namespace Discord.API;

internal class CollapsibleItem
{
    [JsonProperty("label")]
    public string Label { get; set; }

    [JsonProperty("description")]
    public Optional<string> Description { get; set; }

    [JsonProperty("expanded")]
    public Optional<bool> IsExpanded { get; set; }

    [JsonProperty("components")]
    public IMessageComponent[] Components { get; set; }
}
