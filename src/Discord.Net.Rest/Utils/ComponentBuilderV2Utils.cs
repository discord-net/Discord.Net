using Discord.Net.Converters;
using Newtonsoft.Json;

using System;

namespace Discord.Rest;

public static class ComponentBuilderV2Utils
{
    private static Lazy<JsonSerializerSettings> _settings = new(() =>
    {
        var serializer = new JsonSerializerSettings()
        {
            ContractResolver = new DiscordContractResolver()
        };
        return serializer;
    });

    /// <summary>
    ///     Parses a Json string into a <see cref="ComponentBuilderV2"/>.
    /// </summary>
    /// <param name="json">The json string to parse.</param>
    /// <returns>A <see cref="ComponentBuilderV2"/> with populated values from the passed <paramref name="json"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the string passed is not valid json.</exception>
    public static ComponentBuilderV2 Parse(string json)
    {
        var model = JsonConvert.DeserializeObject<API.MessageComponent>(json, _settings.Value);
        var entity = model.ToEntity();
        return entity.Components.ToBuilder();
    }

    /// <summary>
    ///     Tries to parse a Json string into a <see cref="ComponentBuilderV2"/>.
    /// </summary>
    /// <param name="json">The json string to parse.</param>
    /// <param name="builder">The <see cref="ComponentBuilderV2"/> with populated values. An empty instance if method returns <see langword="false"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="json"/> was successfully parsed. <see langword="false"/> if not.</returns>
    public static bool TryParse(string json, out ComponentBuilderV2 builder)
    {
        try
        {
            builder = Parse(json);
            return true;
        }
        catch
        {
            builder = new ComponentBuilderV2();
            return false;
        }
    }
}
