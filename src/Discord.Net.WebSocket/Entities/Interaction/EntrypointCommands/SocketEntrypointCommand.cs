using Model = Discord.API.Interaction;

namespace Discord.WebSocket
{
    /// <summary>
    ///     Represents a WebSocket-based primary entry point command interaction.
    /// </summary>
    public class SocketEntrypointCommand : SocketCommandBase, IApplicationCommandInteraction, IDiscordInteraction
    {
        /// <summary>
        ///     Gets the data associated with this interaction.
        /// </summary>
        public new SocketCommandBaseData Data { get; }

        internal SocketEntrypointCommand(DiscordSocketClient client, Model model, ISocketMessageChannel channel, SocketUser user)
            : base(client, model, channel, user)
        {
            Data = base.Data;
        }

        internal new static SocketInteraction Create(DiscordSocketClient client, Model model, ISocketMessageChannel channel, SocketUser user)
        {
            var entity = new SocketEntrypointCommand(client, model, channel, user);
            entity.Update(model);
            return entity;
        }

        IApplicationCommandInteractionData IApplicationCommandInteraction.Data => Data;
    }
}
