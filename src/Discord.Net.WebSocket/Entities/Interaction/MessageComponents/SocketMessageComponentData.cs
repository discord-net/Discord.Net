using Discord.Rest;
using Newtonsoft.Json.Linq;

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

using Model = Discord.API.MessageComponentInteractionData;

namespace Discord.WebSocket
{
    /// <summary>
    ///     Represents the data sent with a <see cref="InteractionType.MessageComponent"/>.
    /// </summary>
    public class SocketMessageComponentData : IComponentInteractionData
    {
        /// <inheritdoc />
        public string CustomId { get; }

        /// <inheritdoc />
        public ComponentType Type { get; }

        /// <inheritdoc />
        public IReadOnlyCollection<string> Values { get; }

        /// <inheritdoc cref="IComponentInteractionData.Channels"/>
        public IReadOnlyCollection<SocketChannel> Channels { get; }

        /// <inheritdoc cref="IComponentInteractionData.Users"/>
        /// <remarks>Returns <see cref="SocketUser"/> if user is cached, <see cref="RestUser"/> otherwise.</remarks>
        public IReadOnlyCollection<IUser> Users { get; }

        /// <inheritdoc cref="IComponentInteractionData.Roles"/>
        public IReadOnlyCollection<SocketRole> Roles { get; }

        /// <inheritdoc cref="IComponentInteractionData.Members"/>
        public IReadOnlyCollection<SocketGuildUser> Members { get; }

        #region IComponentInteractionData

        /// <inheritdoc />
        IReadOnlyCollection<IChannel> IComponentInteractionData.Channels => Channels;

        /// <inheritdoc />
        IReadOnlyCollection<IUser> IComponentInteractionData.Users => Users;

        /// <inheritdoc />
        IReadOnlyCollection<IRole> IComponentInteractionData.Roles => Roles;

        /// <inheritdoc />
        IReadOnlyCollection<IGuildUser> IComponentInteractionData.Members => Members;

        #endregion

        /// <inheritdoc />
        public string Value { get; }

        /// <inheritdoc />
        public bool? BoolValue { get; }

        /// <inheritdoc />
        public Color? ColorValue { get; }

        internal SocketMessageComponentData(Model model, DiscordSocketClient discord, ClientState state, SocketGuild guild, API.User dmUser)
        {
            CustomId = model.CustomId;
            Type = model.ComponentType;
            Values = model.Values.GetValueOrDefault();
            if (Type is ComponentType.ColorPicker && model.Value.IsSpecified && model.Value.Value?.Type is JTokenType.Integer)
                ColorValue = new Color(model.Value.Value.ToObject<uint>());

            try 
            {
                Value = model.Value.GetValueOrDefault(null)?.ToObject<string>();
            }
            catch (Exception)
            { 
                // value is not a string :(
            } 
            
            try 
            {
                BoolValue = model.Value.GetValueOrDefault(null)?.ToObject<bool>();
            }
            catch (Exception)
            { 
                // value is not a bool :(
            }

            if (model.Resolved.IsSpecified)
            {
                Users = model.Resolved.Value.Users.IsSpecified
                    ? model.Resolved.Value.Users.Value.Select(user => (IUser)state.GetUser(user.Value.Id) ?? RestUser.Create(discord, user.Value)).ToImmutableArray()
                    : null;

                Members = model.Resolved.Value.Members.IsSpecified
                    ? model.Resolved.Value.Members.Value.Select(member =>
                    {
                        member.Value.User = model.Resolved.Value.Users.Value.First(u => u.Key == member.Key).Value;
                        return SocketGuildUser.Create(guild, state, member.Value);
                    }).ToImmutableArray()
                    : null;

                Channels = model.Resolved.Value.Channels.IsSpecified
                    ? model.Resolved.Value.Channels.Value.Select(channel =>
                    {
                        if (channel.Value.Type is ChannelType.DM)
                            return SocketDMChannel.Create(discord, state, channel.Value.Id, dmUser);
                        return (SocketChannel)SocketGuildChannel.Create(guild, state, channel.Value);
                    }).ToImmutableArray()
                    : null;

                Roles = model.Resolved.Value.Roles.IsSpecified
                    ? model.Resolved.Value.Roles.Value.Select(role => SocketRole.Create(guild, state, role.Value)).ToImmutableArray()
                    : null;
            }
        }

        internal SocketMessageComponentData(IInteractableComponent component, DiscordSocketClient discord, ClientState state, SocketGuild guild, API.User dmUser)
        {
            CustomId = component.CustomId;
            Type = component.Type;

            if (component is API.TextInputComponent textInput)
                Value = textInput.Value.GetValueOrDefault();

            if (component is API.SelectMenuComponent select)
            {
                Values = select.Values.GetValueOrDefault(null);

                if (select.Resolved.IsSpecified)
                {
                    Users = select.Resolved.Value.Users.IsSpecified
                        ? select.Resolved.Value.Users.Value.Select(user => (IUser)state.GetUser(user.Value.Id) ?? RestUser.Create(discord, user.Value)).ToImmutableArray()
                        : null;

                    Members = select.Resolved.Value.Members.IsSpecified
                        ? select.Resolved.Value.Members.Value.Select(member =>
                        {
                            member.Value.User = select.Resolved.Value.Users.Value.First(u => u.Key == member.Key).Value;
                            return SocketGuildUser.Create(guild, state, member.Value);
                        }).ToImmutableArray()
                        : null;

                    Channels = select.Resolved.Value.Channels.IsSpecified
                        ? select.Resolved.Value.Channels.Value.Select(channel =>
                        {
                            if (channel.Value.Type is ChannelType.DM)
                                return SocketDMChannel.Create(discord, state, channel.Value.Id, dmUser);
                            return (SocketChannel)SocketGuildChannel.Create(guild, state, channel.Value);
                        }).ToImmutableArray()
                        : null;

                    Roles = select.Resolved.Value.Roles.IsSpecified
                        ? select.Resolved.Value.Roles.Value.Select(role => SocketRole.Create(guild, state, role.Value)).ToImmutableArray()
                        : null;
                }
            }

            if (component is API.FileUploadComponent fileUpload)
            {
                Values = fileUpload.Values.GetValueOrDefault(null);
            }

            if (component is API.CheckboxComponent checkbox)
            {
                BoolValue = checkbox.Value.ToNullable();
            }

            if (component is API.CheckboxGroupComponent checkboxGroup)
            {
                Values = checkboxGroup.Values.GetValueOrDefault(null);
            }

            if (component is API.RadioGroupComponent radioGroup)
            {
                Value = radioGroup.Value.GetValueOrDefault(null);
            }

            if (component is API.ColorPickerComponent colorPicker)
                ColorValue = colorPicker.Value.GetValueOrDefault();
        }
    }
}
