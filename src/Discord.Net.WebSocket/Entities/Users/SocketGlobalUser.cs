using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Model = Discord.API.User;
using PresenceModel = Discord.API.Presence;

namespace Discord.WebSocket
{
    [DebuggerDisplay(@"{DebuggerDisplay,nq}")]
    internal class SocketGlobalUser : SocketUser
    {
        /// <inheritdoc />
        public override bool IsBot { get; internal set; }
        /// <inheritdoc />
        public override string Username { get; internal set; }
        /// <inheritdoc />
        public override ushort DiscriminatorValue { get; internal set; }
        /// <inheritdoc />
        public override string AvatarId { get; internal set; }
        /// <inheritdoc />
        public override string GlobalName { get; internal set; }
        /// <inheritdoc />
        public override string AvatarDecorationHash { get; internal set; }
        /// <inheritdoc />
        public override ulong? AvatarDecorationSkuId { get; internal set; }
        /// <inheritdoc />
        public override PrimaryGuild? PrimaryGuild { get; internal set; }
        private List<WeakReference<SocketPresence>> _presences;

        /// <inheritdoc />
        internal override SocketPresence Presence { get; set; }
        /// <inheritdoc />
        public override bool IsWebhook => false;
        /// <inheritdoc />
        internal override SocketGlobalUser GlobalUser { get => this; set => throw new NotImplementedException(); }

#if NET9_0_OR_GREATER
        private readonly Lock _lockObj = new();
#else
        private readonly object _lockObj = new();
#endif
        private ushort _references;

        private SocketGlobalUser(DiscordSocketClient discord, ulong id)
            : base(discord, id)
        {
        }
        internal static SocketGlobalUser Create(DiscordSocketClient discord, ClientState state, Model model)
        {
            var entity = new SocketGlobalUser(discord, model.Id);
            entity.Update(state, model);
            return entity;
        }

        internal override void Update(PresenceModel model) => UpdatePresence(model);

        internal SocketPresence UpdatePresence(PresenceModel model)
        {
            var candidate = SocketPresence.Create(model);

            lock (_lockObj)
            {
                _presences ??= [];
                SocketPresence match = null;
                for (var i = _presences.Count - 1; i >= 0; i--)
                {
                    if (!_presences[i].TryGetTarget(out var presence))
                        _presences.RemoveAt(i);
                    else if (SocketPresenceComparer.AreEquivalent(presence, candidate))
                        match = presence;
                }

                if (match is null)
                {
                    match = candidate;
                    _presences.Add(new WeakReference<SocketPresence>(match));
                }

                Presence = match;
                return match;
            }
        }

        internal void AddRef()
        {
            checked
            {
                lock (_lockObj)
                    _references++;
            }
        }
        internal void RemoveRef(DiscordSocketClient discord)
        {
            lock (_lockObj)
            {
                if (--_references <= 0)
                    discord.RemoveUser(Id);
            }
        }

        private string DebuggerDisplay => DiscriminatorValue != 0
            ? $"{Username}#{Discriminator} ({Id}{(IsBot ? ", Bot" : "")}, Guild)"
            : $"{Username} ({Id}{(IsBot ? ", Bot" : "")}, Guild)";

        internal new SocketGlobalUser Clone() => MemberwiseClone() as SocketGlobalUser;
    }
}
