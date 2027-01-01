using System.IO;

using Discord.Rest;
using Discord.WebSocket;
using Newtonsoft.Json;
using Xunit;

using Model = Discord.API.User;

namespace Discord
{
    /// <summary>
    ///     Tests for how users handle <c>avatar_decoration_data</c> in API payloads.
    /// </summary>
    public class UserAvatarDecorationTests
    {
        private const ulong UserId = 163184946742034432;
        private const string DecorationHash = "a_1234567890abcdef";
        private const ulong DecorationSkuId = 1234567890;

        private static Model Deserialize(string json)
        {
            using var reader = new JsonTextReader(new StringReader(json));
            var model = DiscordRestClient.Serializer.Deserialize<Model>(reader);
            model.Id = UserId;
            return model;
        }

        private static Model ModelWithDecoration()
            => Deserialize($"{{\"avatar_decoration_data\": {{\"asset\": \"{DecorationHash}\", \"sku_id\": \"{DecorationSkuId}\"}}}}");
        private static Model ModelWithNullDecoration()
            => Deserialize("{\"avatar_decoration_data\": null}");
        private static Model ModelWithUnspecifiedDecoration()
            => Deserialize("{}");

        /// <summary>
        ///     Tests that an explicit <c>null</c> is deserialized as a specified optional with a null value,
        ///     which is what the update methods rely on to tell "removed" apart from "not included".
        /// </summary>
        [Fact]
        public void ExplicitNull_IsSpecifiedWithNullValue()
        {
            var model = ModelWithNullDecoration();

            Assert.True(model.AvatarDecoration.IsSpecified);
            Assert.Null(model.AvatarDecoration.Value);
            Assert.False(ModelWithUnspecifiedDecoration().AvatarDecoration.IsSpecified);
        }

        [Fact]
        public void RestUser_ClearsDecoration_WhenExplicitlyNull()
        {
            using var client = new DiscordRestClient();
            var user = RestUser.Create(client, ModelWithDecoration());
            Assert.Equal(DecorationHash, user.AvatarDecorationHash);
            Assert.Equal(DecorationSkuId, user.AvatarDecorationSkuId);

            user.Update(ModelWithNullDecoration());

            Assert.Null(user.AvatarDecorationHash);
            Assert.Null(user.AvatarDecorationSkuId);
            Assert.Null(user.GetAvatarDecorationUrl());
        }

        [Fact]
        public void RestUser_KeepsDecoration_WhenUnspecified()
        {
            using var client = new DiscordRestClient();
            var user = RestUser.Create(client, ModelWithDecoration());

            user.Update(ModelWithUnspecifiedDecoration());

            Assert.Equal(DecorationHash, user.AvatarDecorationHash);
            Assert.Equal(DecorationSkuId, user.AvatarDecorationSkuId);
        }

        [Fact]
        public void SocketUser_ClearsDecoration_WhenExplicitlyNull()
        {
            using var client = new DiscordSocketClient();
            var state = new ClientState(0, 0);
            var user = SocketGlobalUser.Create(client, state, ModelWithDecoration());
            Assert.Equal(DecorationHash, user.AvatarDecorationHash);
            Assert.Equal(DecorationSkuId, user.AvatarDecorationSkuId);

            var hasChanges = user.Update(state, ModelWithNullDecoration());

            Assert.True(hasChanges);
            Assert.Null(user.AvatarDecorationHash);
            Assert.Null(user.AvatarDecorationSkuId);
            Assert.Null(user.GetAvatarDecorationUrl());
        }

        [Fact]
        public void SocketUser_KeepsDecoration_WhenUnspecified()
        {
            using var client = new DiscordSocketClient();
            var state = new ClientState(0, 0);
            var user = SocketGlobalUser.Create(client, state, ModelWithDecoration());

            var hasChanges = user.Update(state, ModelWithUnspecifiedDecoration());

            Assert.False(hasChanges);
            Assert.Equal(DecorationHash, user.AvatarDecorationHash);
            Assert.Equal(DecorationSkuId, user.AvatarDecorationSkuId);
        }

        [Fact]
        public void SocketUser_ReportsNoChanges_WhenAlreadyWithoutDecoration()
        {
            using var client = new DiscordSocketClient();
            var state = new ClientState(0, 0);
            var user = SocketGlobalUser.Create(client, state, ModelWithNullDecoration());

            var hasChanges = user.Update(state, ModelWithNullDecoration());

            Assert.False(hasChanges);
            Assert.Null(user.AvatarDecorationHash);
            Assert.Null(user.AvatarDecorationSkuId);
        }

        [Fact]
        public void SocketUser_UpdatesDecoration_WhenChanged()
        {
            using var client = new DiscordSocketClient();
            var state = new ClientState(0, 0);
            var user = SocketGlobalUser.Create(client, state, ModelWithDecoration());

            var hasChanges = user.Update(state, Deserialize("{\"avatar_decoration_data\": {\"asset\": \"a_other\", \"sku_id\": \"42\"}}"));

            Assert.True(hasChanges);
            Assert.Equal("a_other", user.AvatarDecorationHash);
            Assert.Equal(42ul, user.AvatarDecorationSkuId);
        }
    }
}
