using Discord.Rest;
using Newtonsoft.Json;
using System.IO;
using Xunit;

namespace Discord
{
    /// <summary>
    ///     Tests for reading attachments from Discord's REST responses.
    /// </summary>
    public class AttachmentTests
    {
        private static API.Attachment Parse(string json)
        {
            using var reader = new JsonTextReader(new StringReader(json));
            return DiscordRestClient.Serializer.Deserialize<API.Attachment>(reader);
        }

        private const string Common = "\"id\":\"1\",\"filename\":\"a.png\",\"size\":1,\"url\":\"https://example.com/a.png\",\"proxy_url\":\"https://example.com/a.png\"";

        /// <summary>
        ///     Tests that an attachment with <c>"clip_created_at": null</c>, which Discord sends for attachments that are not clips
        ///     (for example inside <c>referenced_message</c>), is read as if the field was not there.
        /// </summary>
        [Fact]
        public void ClipCreatedAt_Null_IsRead()
        {
            var model = Parse($"{{{Common},\"clip_created_at\":null}}");

            Assert.True(model.ClipCreatedAt.IsSpecified);
            Assert.Null(model.ClipCreatedAt.Value);

            var attachment = RestAttachmentFactory.Create(model);
            Assert.Null(attachment.ClipCreatedAt);
        }

        /// <summary>
        ///     Tests that a real clip date is still read.
        /// </summary>
        [Fact]
        public void ClipCreatedAt_Value_IsRead()
        {
            var model = Parse($"{{{Common},\"clip_created_at\":\"2024-01-02T03:04:05+00:00\"}}");

            Assert.Equal(new System.DateTimeOffset(2024, 1, 2, 3, 4, 5, System.TimeSpan.Zero), RestAttachmentFactory.Create(model).ClipCreatedAt);
        }

        /// <summary>
        ///     Tests that an attachment without the field is still read.
        /// </summary>
        [Fact]
        public void ClipCreatedAt_Missing_IsRead()
        {
            var model = Parse($"{{{Common}}}");

            Assert.False(model.ClipCreatedAt.IsSpecified);
            Assert.Null(RestAttachmentFactory.Create(model).ClipCreatedAt);
        }
    }

    internal static class RestAttachmentFactory
    {
        public static IAttachment Create(API.Attachment model) => Attachment.Create(model, discord: null);
    }
}
