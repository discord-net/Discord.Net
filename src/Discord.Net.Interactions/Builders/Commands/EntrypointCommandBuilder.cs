using System;
using System.Collections.Generic;

namespace Discord.Interactions.Builders
{
    /// <summary>
    ///     Represents a builder for creating <see cref="EntrypointCommandInfo"/>.
    /// </summary>
    public sealed class EntrypointCommandBuilder : CommandBuilder<EntrypointCommandInfo, EntrypointCommandBuilder, CommandParameterBuilder>
    {
        protected override EntrypointCommandBuilder Instance => this;

        /// <summary>
        ///     Gets the description of this command.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        ///     Gets how this command is handled.
        /// </summary>
        public EntrypointCommandHandlerType HandlerType { get; set; } = EntrypointCommandHandlerType.AppHandler;

        /// <summary>
        ///     Gets the default permission of this command.
        /// </summary>
        [Obsolete($"To be deprecated soon, use {nameof(IsEnabledInDm)} and {nameof(DefaultMemberPermissions)} instead.")]
        public bool DefaultPermission { get; set; } = true;

        /// <summary>
        ///     Gets whether this command can be used in DMs.
        /// </summary>
        public bool IsEnabledInDm { get; set; } = true;

        /// <summary>
        ///     Gets whether this command is age restricted.
        /// </summary>
        public bool IsNsfw { get; set; }

        /// <summary>
        ///     Gets the default permissions needed for executing this command.
        /// </summary>
        public GuildPermission? DefaultMemberPermissions { get; set; }

        /// <summary>
        ///     Gets the install method for this command.
        /// </summary>
        public HashSet<ApplicationIntegrationType> IntegrationTypes { get; set; }

        /// <summary>
        ///     Gets the contexts this command can be executed in.
        /// </summary>
        public HashSet<InteractionContextType> ContextTypes { get; set; }

        internal EntrypointCommandBuilder(ModuleBuilder module) : base(module)
        {
            InitializeFromModule(module);
        }

        /// <summary>
        ///     Initializes a new <see cref="EntrypointCommandBuilder"/>.
        /// </summary>
        /// <param name="module">Parent module of this command.</param>
        /// <param name="name">Name of this command.</param>
        /// <param name="callback">Execution callback of this command.</param>
        public EntrypointCommandBuilder(ModuleBuilder module, string name, ExecuteCallback callback)
            : base(module, name, callback)
        {
            InitializeFromModule(module);
        }

        private void InitializeFromModule(ModuleBuilder module)
        {
            IntegrationTypes = module.IntegrationTypes;
            ContextTypes = module.ContextTypes;
#pragma warning disable CS0618 // Type or member is obsolete
            DefaultPermission = module.DefaultPermission;
            IsEnabledInDm = module.IsEnabledInDm;
#pragma warning restore CS0618 // Type or member is obsolete
            DefaultMemberPermissions = module.DefaultMemberPermissions;
            IsNsfw = module.IsNsfw;
            IgnoreGroupNames = true;
        }

        /// <inheritdoc/>
        public override EntrypointCommandBuilder AddParameter(Action<CommandParameterBuilder> configure)
            => throw new InvalidOperationException("Primary entry point commands cannot have parameters.");

        /// <summary>
        ///     Sets the description of this command.
        /// </summary>
        public EntrypointCommandBuilder WithDescription(string description)
        {
            Description = description;
            return this;
        }

        /// <summary>
        ///     Sets how this command is handled.
        /// </summary>
        public EntrypointCommandBuilder WithHandlerType(EntrypointCommandHandlerType handlerType)
        {
            HandlerType = handlerType;
            return this;
        }

        /// <summary>
        ///     Sets the default member permissions required to use this command.
        /// </summary>
        public EntrypointCommandBuilder WithDefaultMemberPermissions(GuildPermission permissions)
        {
            DefaultMemberPermissions = permissions;
            return this;
        }

        /// <summary>
        ///     Sets the install methods for this command.
        /// </summary>
        public EntrypointCommandBuilder WithIntegrationTypes(params ApplicationIntegrationType[] integrationTypes)
        {
            IntegrationTypes = integrationTypes is not null ? new HashSet<ApplicationIntegrationType>(integrationTypes) : null;
            return this;
        }

        /// <summary>
        ///     Sets the contexts this command can be executed in.
        /// </summary>
        public EntrypointCommandBuilder WithContextTypes(params InteractionContextType[] contextTypes)
        {
            ContextTypes = contextTypes is not null ? new HashSet<InteractionContextType>(contextTypes) : null;
            return this;
        }

        internal override EntrypointCommandInfo Build(ModuleInfo module, InteractionService commandService)
            => new(this, module, commandService);
    }
}
