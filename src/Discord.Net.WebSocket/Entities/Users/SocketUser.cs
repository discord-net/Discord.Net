using Discord.Rest;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Model = Discord.API.User;
using PresenceModel = Discord.API.Presence;

namespace Discord.WebSocket
{
    /// <summary>
    ///     Represents a WebSocket-based user.
    /// </summary>
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    public abstract class SocketUser : SocketEntity<ulong>, IUser
    {
        /// <inheritdoc />
        public abstract bool IsBot { get; internal set; }
        /// <inheritdoc />
        public abstract string Username { get; internal set; }
        /// <inheritdoc />
        public abstract ushort DiscriminatorValue { get; internal set; }
        /// <inheritdoc />
        public abstract string AvatarId { get; internal set; }
        /// <inheritdoc />
        public abstract bool IsWebhook { get; }
        /// <inheritdoc />
        public UserProperties? PublicFlags { get; private set; }
        internal abstract SocketGlobalUser GlobalUser { get; set; }
        internal abstract SocketPresence Presence { get; set; }

        /// <inheritdoc />
        public abstract string GlobalName { get; internal set; }

        /// <inheritdoc />
        public DateTimeOffset CreatedAt => SnowflakeUtils.FromSnowflake(Id);
        /// <inheritdoc />
        public string Discriminator => DiscriminatorValue.ToString("D4");
        /// <inheritdoc />
        public string Mention => MentionUtils.MentionUser(Id);
        /// <inheritdoc />
        public UserStatus Status => Presence.Status;
        /// <inheritdoc />
        public IReadOnlyCollection<ClientType> ActiveClients => Presence.ActiveClients ?? ImmutableHashSet<ClientType>.Empty;
        /// <inheritdoc />
        public IReadOnlyCollection<IActivity> Activities => Presence.Activities ?? ImmutableList<IActivity>.Empty;

        /// <inheritdoc />
        public abstract string AvatarDecorationHash { get; internal set; }

        /// <inheritdoc />
        public abstract ulong? AvatarDecorationSkuId { get; internal set; }

        /// <inheritdoc />
        public abstract PrimaryGuild? PrimaryGuild { get; internal set; }

        /// <summary>
        ///     Gets mutual guilds shared with this user.
        /// </summary>
        /// <remarks>
        ///     This property will only include guilds in the same <see cref="DiscordSocketClient"/>.
        /// </remarks>
        public IReadOnlyCollection<SocketGuild> MutualGuilds
            => Discord.Guilds.Where(g => g.GetUser(Id) != null).ToImmutableArray();

        internal SocketUser(DiscordSocketClient discord, ulong id)
            : base(discord, id)
        {
        }
        internal virtual bool Update(ClientState state, Model model)
        {
            Presence ??= new SocketPresence();
            bool hasChanges = false;
            if (model.Avatar.IsSpecified && model.Avatar.Value != AvatarId)
            {
                AvatarId = model.Avatar.Value;
                hasChanges = true;
            }
            if (model.Discriminator.IsSpecified)
            {
                var newVal = ushort.Parse(model.Discriminator.GetValueOrDefault(null) ?? "0", NumberStyles.None, CultureInfo.InvariantCulture);
                if (newVal != DiscriminatorValue)
                {
                    DiscriminatorValue = ushort.Parse(model.Discriminator.GetValueOrDefault(null) ?? "0", NumberStyles.None, CultureInfo.InvariantCulture);
                    hasChanges = true;
                }
            }
            if (model.Bot.IsSpecified && model.Bot.Value != IsBot)
            {
                IsBot = model.Bot.Value;
                hasChanges = true;
            }
            if (model.Username.IsSpecified && model.Username.Value != Username)
            {
                Username = model.Username.Value;
                hasChanges = true;
            }
            if (model.PublicFlags.IsSpecified && model.PublicFlags.Value != PublicFlags)
            {
                PublicFlags = model.PublicFlags.Value;
                hasChanges = true;
            }
            if (model.GlobalName.IsSpecified && model.GlobalName.Value != GlobalName)
            {
                GlobalName = model.GlobalName.Value;
                hasChanges = true;
            }
            if (model.AvatarDecoration.IsSpecified)
            {
                var newAvatarDecorationHash = model.AvatarDecoration.Value?.Asset;
                var newAvatarDecorationSkuId = model.AvatarDecoration.Value?.SkuId;
                if (newAvatarDecorationHash != AvatarDecorationHash || newAvatarDecorationSkuId != AvatarDecorationSkuId)
                {
                    AvatarDecorationHash = newAvatarDecorationHash;
                    AvatarDecorationSkuId = newAvatarDecorationSkuId;
                    hasChanges = true;
                }
            }

            if (model.PrimaryGuild.IsSpecified)
            {
                if (model.PrimaryGuild.Value is null)
                {
                    if (PrimaryGuild is not null)
                        hasChanges = true;
                    PrimaryGuild = null;
                }
                else
                {
                    if (PrimaryGuild?.GuildId != model.PrimaryGuild.Value.GuildId ||
                        PrimaryGuild?.BadgeHash != model.PrimaryGuild.Value.BadgeHash ||
                        PrimaryGuild?.Tag != model.PrimaryGuild.Value.Tag ||
                        PrimaryGuild?.IdentityEnabled != model.PrimaryGuild.Value.IdentityEnabled)
                    {
                        PrimaryGuild = new(
                            model.PrimaryGuild.Value.GuildId,
                            model.PrimaryGuild.Value.IdentityEnabled,
                            model.PrimaryGuild.Value.Tag,
                            model.PrimaryGuild.Value.BadgeHash);

                        hasChanges = true;
                    }
                }
            }

            return hasChanges;
        }

        internal virtual void Update(PresenceModel model)
        {
            Presence ??= new SocketPresence();
            Presence.Update(model);
        }

        /// <inheritdoc />
        public async Task<IDMChannel> CreateDMChannelAsync(RequestOptions options = null)
            => await UserHelper.CreateDMChannelAsync(this, Discord, options).ConfigureAwait(false);

        /// <inheritdoc />
        public string GetAvatarUrl(ImageFormat format = ImageFormat.Auto, ushort size = 128)
            => CDN.GetUserAvatarUrl(Id, AvatarId, size, format);

        /// <inheritdoc />
        public string GetDefaultAvatarUrl()
            => DiscriminatorValue != 0
                ? CDN.GetDefaultUserAvatarUrl(DiscriminatorValue)
                : CDN.GetDefaultUserAvatarUrl(Id);

        /// <inheritdoc />
        public virtual string GetDisplayAvatarUrl(ImageFormat format = ImageFormat.Auto, ushort size = 128)
            => GetAvatarUrl(format, size) ?? GetDefaultAvatarUrl();

        public string GetAvatarDecorationUrl()
            => AvatarDecorationHash is not null
                ? CDN.GetAvatarDecorationUrl(AvatarDecorationHash)
                : null;

        /// <summary>
        ///     Gets the full name of the user (e.g. Example#0001).
        /// </summary>
        /// <returns>
        ///     The full name of the user.
        /// </returns>
        public override string ToString() => Format.UsernameAndDiscriminator(this, Discord.FormatUsersInBidirectionalUnicode);
        private string DebuggerDisplay => $"{Format.UsernameAndDiscriminator(this, Discord.FormatUsersInBidirectionalUnicode)} ({Id}{(IsBot ? ", Bot" : "")})";
        internal SocketUser Clone() => MemberwiseClone() as SocketUser;
    }
}
