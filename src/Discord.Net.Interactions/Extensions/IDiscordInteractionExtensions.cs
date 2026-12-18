using System;
using System.Linq;
using System.Threading.Tasks;

namespace Discord.Interactions
{
    public static class IDiscordInteractionExtentions
    {
        /// <summary>
        ///     Respond to an interaction with a <see cref="IModal"/>.
        /// </summary>
        /// <typeparam name="T">Type of the <see cref="IModal"/> implementation.</typeparam>
        /// <param name="interaction">The interaction to respond to.</param>
        /// <param name="customId">The custom id of the modal.</param>
        /// <param name="modifyModal">Delegate that can be used to modify the modal.</param>
        /// <param name="options">The request options for this <see langword="async"/> request.</param>
        /// <returns>A task that represents the asynchronous operation of responding to the interaction.</returns>
        public static Task RespondWithModalAsync<T>(this IDiscordInteraction interaction, string customId, RequestOptions options = null, Action<ModalBuilder> modifyModal = null)
            where T : class, IModal
        {
            if (!ModalUtils.TryGet<T>(out var modalInfo))
                throw new ArgumentException($"{typeof(T).FullName} isn't referenced by any registered Modal Interaction Command and doesn't have a cached {typeof(ModalInfo)}");

            return SendModalResponseAsync<T>(interaction, customId, modalInfo, null, options, modifyModal);
        }

        /// <summary>
        ///     Respond to an interaction with a <see cref="IModal"/>.
        /// </summary>
        /// <remarks>
        ///     This method overload uses the <paramref name="interactionService"/> parameter to create a new <see cref="ModalInfo"/>
        ///     if there isn't a built one already in cache.
        /// </remarks>
        /// <typeparam name="T">Type of the <see cref="IModal"/> implementation.</typeparam>
        /// <param name="interaction">The interaction to respond to.</param>
        /// <param name="customId">The custom id of the modal.</param>
        /// <param name="interactionService">Interaction service instance that should be used to build <see cref="ModalInfo"/>s.</param>
        /// <param name="options">The request options for this <see langword="async"/> request.</param>
        /// <param name="modifyModal">Delegate that can be used to modify the modal.</param>
        /// <returns>A task that represents the asynchronous operation of responding to the interaction.</returns>
        public static Task RespondWithModalAsync<T>(this IDiscordInteraction interaction, string customId, InteractionService interactionService,
            RequestOptions options = null, Action<ModalBuilder> modifyModal = null)
            where T : class, IModal
        {
            var modalInfo = ModalUtils.GetOrAdd<T>(interactionService);

            return SendModalResponseAsync<T>(interaction, customId, modalInfo, null, options, modifyModal);
        }

        /// <summary>
        ///     Respond to an interaction with an <see cref="IModal"/> and fills the value fields of the modal using the property values of the provided
        ///     instance.
        /// </summary>
        /// <typeparam name="T">Type of the <see cref="IModal"/> implementation.</typeparam>
        /// <param name="interaction">The interaction to respond to.</param>
        /// <param name="customId">The custom id of the modal.</param>
        /// <param name="modal">The <see cref="IModal"/> instance to get field values from.</param>
        /// <param name="options">The request options for this <see langword="async"/> request.</param>
        /// <param name="modifyModal">Delegate that can be used to modify the modal.</param>
        /// <returns>A task that represents the asynchronous operation of responding to the interaction.</returns>
        public static Task RespondWithModalAsync<T>(this IDiscordInteraction interaction, string customId, T modal, RequestOptions options = null,
            Action<ModalBuilder> modifyModal = null)
            where T : class, IModal
        {
            if (!ModalUtils.TryGet<T>(out var modalInfo))
                throw new ArgumentException($"{typeof(T).FullName} isn't referenced by any registered Modal Interaction Command and doesn't have a cached {typeof(ModalInfo)}");

            return SendModalResponseAsync(interaction, customId, modalInfo, modal, options, modifyModal);
        }

        public static async Task<Modal> ToModalAsync<T>(this IDiscordInteraction interaction, string customId, ModalInfo modalInfo, T modalInstance = null, RequestOptions options = null, Action<ModalBuilder> modifyModal = null)
            where T : class, IModal
        {
            if (!modalInfo.Type.IsAssignableFrom(typeof(T)))
                throw new ArgumentException($"{modalInfo.Type.FullName} isn't assignable from {typeof(T).FullName}.");

            var builder = new ModalBuilder(modalInstance?.Title ?? modalInfo.Title, customId);

            foreach (var input in modalInfo.Components)
                switch (input)
                {
                    case TextInputComponentInfo textComponent:
                        {
                            var inputBuilder = new TextInputBuilder(textComponent.CustomId, textComponent.Style, textComponent.Placeholder, textComponent.IsRequired ? textComponent.MinLength : null,
                            textComponent.MaxLength, textComponent.IsRequired, id: textComponent.Id);

                            var instanceValue = modalInstance is not null ? textComponent.Getter(modalInstance) : null;
                            await textComponent.TypeConverter.WriteAsync(inputBuilder, interaction, textComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(textComponent.Label, inputBuilder, textComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    case SelectMenuComponentInfo selectMenuComponent:
                        {
                            var inputBuilder = new SelectMenuBuilder(selectMenuComponent.CustomId, selectMenuComponent.Options.Select(x => new SelectMenuOptionBuilder(x)).ToList(), selectMenuComponent.Placeholder, selectMenuComponent.MaxValues, selectMenuComponent.MinValues, false, isRequired: selectMenuComponent.IsRequired, id: selectMenuComponent.Id);

                            var instanceValue = modalInstance is not null ? selectMenuComponent.Getter(modalInstance) : null;
                            await selectMenuComponent.TypeConverter.WriteAsync(inputBuilder, interaction, selectMenuComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(selectMenuComponent.Label, inputBuilder, selectMenuComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    case SnowflakeSelectComponentInfo snowflakeSelectComponent:
                        {
                            var channelTypes = snowflakeSelectComponent is ChannelSelectComponentInfo channelSelectComponent ? channelSelectComponent.ChannelTypes : null;
                            var inputBuilder = new SelectMenuBuilder(snowflakeSelectComponent.CustomId, null, snowflakeSelectComponent.Placeholder, snowflakeSelectComponent.MaxValues, snowflakeSelectComponent.MinValues, false, snowflakeSelectComponent.ComponentType, channelTypes?.ToList(), snowflakeSelectComponent.DefaultValues.ToList(), snowflakeSelectComponent.Id, snowflakeSelectComponent.IsRequired);

                            var instanceValue = modalInstance is not null ? snowflakeSelectComponent.Getter(modalInstance) : null;
                            await snowflakeSelectComponent.TypeConverter.WriteAsync(inputBuilder, interaction, snowflakeSelectComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(snowflakeSelectComponent.Label, inputBuilder, snowflakeSelectComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    case FileUploadComponentInfo fileUploadComponent:
                        {
                            var inputBuilder = new FileUploadComponentBuilder(fileUploadComponent.CustomId, fileUploadComponent.MinValues, fileUploadComponent.MaxValues, fileUploadComponent.IsRequired, fileUploadComponent.Id, fileUploadComponent.FileTypes);

                            var instanceValue = modalInstance is not null ? fileUploadComponent.Getter(modalInstance) : null;
                            await fileUploadComponent.TypeConverter.WriteAsync(inputBuilder, interaction, fileUploadComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(fileUploadComponent.Label, inputBuilder, fileUploadComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    case TextDisplayComponentInfo textDisplayComponent:
                        {
                            var instanceValue = modalInstance is not null ? textDisplayComponent.Getter(modalInstance).ToString() : null;
                            var content = instanceValue ?? (textDisplayComponent.DefaultValue as string) ?? textDisplayComponent.Content;

                            var componentBuilder = new TextDisplayBuilder(content, textDisplayComponent.Id);
                            builder.AddTextDisplay(componentBuilder);
                        }
                        break;
                    case CheckboxComponentInfo checkboxComponent:
                        {
                            var inputBuilder = new CheckboxBuilder(checkboxComponent.CustomId, checkboxComponent.DefaultState, checkboxComponent.Id);

                            var instanceValue = modalInstance is not null ? checkboxComponent.Getter(modalInstance) : null;
                            await checkboxComponent.TypeConverter.WriteAsync(inputBuilder, interaction, checkboxComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(checkboxComponent.Label, inputBuilder, checkboxComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    case ColorPickerComponentInfo colorPickerComponent:
                        {
                            var inputBuilder = new Discord.ColorPickerBuilder(colorPickerComponent.CustomId, colorPickerComponent.DefaultColor, colorPickerComponent.IsRequired, colorPickerComponent.Id);

                            var instanceValue = modalInstance is not null ? colorPickerComponent.Getter(modalInstance) : colorPickerComponent.DefaultColor;
                            await colorPickerComponent.TypeConverter.WriteAsync(inputBuilder, interaction, colorPickerComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(colorPickerComponent.Label, inputBuilder, colorPickerComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    case CheckboxGroupComponentInfo checkboxGroupComponent:
                    {
                        var inputBuilder = new CheckboxGroupBuilder(checkboxGroupComponent.CustomId,
                            checkboxGroupComponent.Options.Select(x => new CheckboxGroupOptionProperties(x.Value, x.Label, x.Description, x.DefaultState)).ToList(),
                            checkboxGroupComponent.MinValues,
                            checkboxGroupComponent.MaxValues,
                            checkboxGroupComponent.IsRequired,
                            checkboxGroupComponent.Id);

                        var instanceValue = modalInstance is not null
                            ? checkboxGroupComponent.Getter(modalInstance)
                            : null;
                        await checkboxGroupComponent.TypeConverter.WriteAsync(inputBuilder, interaction,
                            checkboxGroupComponent, instanceValue);

                        var labelBuilder = new LabelBuilder(checkboxGroupComponent.Label, inputBuilder,
                            checkboxGroupComponent.Description);
                        builder.AddLabel(labelBuilder);
                    }
                        break;
                    case RadioGroupComponentInfo radioGroupComponent:
                        {
                            var inputBuilder = new RadioGroupBuilder(radioGroupComponent.CustomId,
                                radioGroupComponent.Options.Select(x => new RadioGroupOptionProperties(x.Value, x.Label, x.Description, x.IsDefault)).ToList(),
                                radioGroupComponent.IsRequired, radioGroupComponent.Id);

                            var instanceValue =
                                modalInstance is not null ? radioGroupComponent.Getter(modalInstance) : null;
                            await radioGroupComponent.TypeConverter.WriteAsync(inputBuilder, interaction,
                                radioGroupComponent, instanceValue);

                            var labelBuilder = new LabelBuilder(radioGroupComponent.Label, inputBuilder,
                                radioGroupComponent.Description);
                            builder.AddLabel(labelBuilder);
                        }
                        break;
                    default:
                        throw new InvalidOperationException($"{input.GetType().FullName} isn't a valid component info class");
                }

            modifyModal?.Invoke(builder);

            return builder.Build();
        }

        private static async Task SendModalResponseAsync<T>(IDiscordInteraction interaction, string customId, ModalInfo modalInfo, T modalInstance = null, RequestOptions options = null, Action<ModalBuilder> modifyModal = null)
            where T : class, IModal
        {
            var modal = await interaction.ToModalAsync(customId, modalInfo, modalInstance, options, modifyModal);

            await interaction.RespondWithModalAsync(modal, options);
        }
    }
}
