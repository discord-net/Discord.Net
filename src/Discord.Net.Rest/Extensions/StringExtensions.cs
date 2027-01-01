using Discord.Net.Converters;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace Discord.Rest
{
    /// <summary>
    ///     Responsible for formatting certain entities as Json <see langword="string"/>, to reuse later on.
    /// </summary>
    public static class StringExtensions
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
        ///     Gets a Json formatted <see langword="string"/> from an <see cref="EmbedBuilder"/>.
        /// </summary>
        /// <remarks>
        ///     See <see cref="EmbedBuilderUtils.TryParse(string, out EmbedBuilder)"/> to parse Json back into embed.
        /// </remarks>
        /// <param name="builder">The builder to format as Json <see langword="string"/>.</param>
        /// <param name="formatting">The formatting in which the Json will be returned.</param>
        /// <returns>A Json <see langword="string"/> containing the data from the <paramref name="builder"/>.</returns>
        public static string ToJsonString(this EmbedBuilder builder, Formatting formatting = Formatting.Indented)
            => ToJsonString(builder.Build(), formatting);

        /// <summary>
        ///     Gets a Json formatted <see langword="string"/> from an <see cref="Embed"/>.
        /// </summary>
        /// <remarks>
        ///     See <see cref="EmbedBuilderUtils.TryParse(string, out EmbedBuilder)"/> to parse Json back into embed.
        /// </remarks>
        /// <param name="embed">The embed to format as Json <see langword="string"/>.</param>
        /// <param name="formatting">The formatting in which the Json will be returned.</param>
        /// <returns>A Json <see langword="string"/> containing the data from the <paramref name="embed"/>.</returns>
        public static string ToJsonString(this Embed embed, Formatting formatting = Formatting.Indented)
            => JsonConvert.SerializeObject(embed.ToModel(), formatting, _settings.Value);

        /// <summary>
        ///     Gets a Json formatted <see langword="string"/> from an <see cref="ComponentBuilderV2"/>.
        /// </summary>
        /// <remarks>
        ///     See <see cref="ComponentBuilderV2Utils.TryParse(string, out ComponentBuilderV2)"/> to parse Json back into components.
        /// </remarks>
        /// <param name="builder">The builder to format as Json <see langword="string"/>.</param>
        /// <param name="formatting">The formatting in which the Json will be returned.</param>
        /// <returns>A Json <see langword="string"/> containing the data from the <paramref name="builder"/>.</returns>
        public static string ToJsonString(this ComponentBuilderV2 builder, Formatting formatting = Formatting.Indented)
            => ToJsonString(builder.Build(), formatting);

        /// <summary>
        ///     Gets a Json formatted <see langword="string"/> from an <see cref="MessageComponent"/>.
        /// </summary>
        /// <remarks>
        ///     See <see cref="ComponentBuilderV2Utils.TryParse(string, out ComponentBuilderV2)"/> to parse Json back into components.
        /// </remarks>
        /// <param name="component">The message component to format as Json <see langword="string"/>.</param>
        /// <param name="formatting">The formatting in which the Json will be returned.</param>
        /// <returns>A Json <see langword="string"/> containing the data from the <paramref name="components"/>.</returns>
        public static string ToJsonString(this MessageComponent component, Formatting formatting = Formatting.Indented)
            => JsonConvert.SerializeObject(component.ToModel(), formatting, _settings.Value);
    }
}
