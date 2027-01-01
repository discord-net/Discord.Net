using Newtonsoft.Json;
using System;

namespace Discord.API;

internal class MessageComponent
{
    [JsonProperty("components")]
    public IMessageComponent[] Components { get; set; }
}
