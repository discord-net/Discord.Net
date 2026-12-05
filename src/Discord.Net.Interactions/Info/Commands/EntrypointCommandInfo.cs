using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

namespace Discord.Interactions;

/// <summary>
///     Represents the info class of a primary entry point command.
/// </summary>
public class EntrypointCommandInfo : CommandInfo<CommandParameterInfo>, IApplicationCommandInfo
{
    /// <summary>
    ///     Gets the description of this command.
    /// </summary>
    public string Description { get; }

    /// <inheritdoc/>
    public ApplicationCommandType CommandType => ApplicationCommandType.PrimaryEntryPoint;

    /// <summary>
    ///     Gets how this command is handled.
    /// </summary>
    public EntrypointCommandHandlerType HandlerType { get; }

    /// <inheritdoc/>
    public bool DefaultPermission { get; }

    /// <inheritdoc/>
    public bool IsEnabledInDm { get; }

    /// <inheritdoc/>
    public bool IsNsfw { get; }

    /// <inheritdoc/>
    public GuildPermission? DefaultMemberPermissions { get; }

    /// <inheritdoc/>
    public IReadOnlyCollection<InteractionContextType> ContextTypes { get; }

    /// <inheritdoc/>
    public IReadOnlyCollection<ApplicationIntegrationType> IntegrationTypes { get; }

    /// <inheritdoc/>
    public override IReadOnlyList<CommandParameterInfo> Parameters { get; }

    /// <inheritdoc/>
    public override bool SupportsWildCards => false;

    /// <inheritdoc/>
    public override bool IgnoreGroupNames => true;

    internal EntrypointCommandInfo(Builders.EntrypointCommandBuilder builder, ModuleInfo module, InteractionService commandService)
        : base(builder, module, commandService)
    {
        Description = builder.Description;
        HandlerType = builder.HandlerType;
#pragma warning disable CS0618 // Type or member is obsolete
        DefaultPermission = builder.DefaultPermission;
#pragma warning restore CS0618 // Type or member is obsolete
        IsEnabledInDm = builder.IsEnabledInDm;
        IsNsfw = builder.IsNsfw;
        DefaultMemberPermissions = builder.DefaultMemberPermissions;
        ContextTypes = builder.ContextTypes?.ToImmutableArray();
        IntegrationTypes = builder.IntegrationTypes?.ToImmutableArray();
        Parameters = Array.Empty<CommandParameterInfo>();
    }

    /// <inheritdoc/>
    public override Task<IResult> ExecuteAsync(IInteractionContext context, IServiceProvider services)
    {
        if (context.Interaction is not IApplicationCommandInteraction interaction ||
            interaction.Data.Type != ApplicationCommandType.PrimaryEntryPoint)
        {
            return Task.FromResult((IResult)ExecuteResult.FromError(InteractionCommandError.ParseFailed,
                $"Provided {nameof(IInteractionContext)} doesn't belong to a primary entry point command interaction"));
        }

        return base.ExecuteAsync(context, services);
    }

    /// <inheritdoc/>
    protected override Task<IResult> ParseArgumentsAsync(IInteractionContext context, IServiceProvider services)
        => Task.FromResult((IResult)ParseResult.FromSuccess(Array.Empty<object>()));

    /// <inheritdoc/>
    protected override Task InvokeModuleEvent(IInteractionContext context, IResult result)
        => CommandService._entryPointCommandExecutedEvent.InvokeAsync(this, context, result);

    /// <inheritdoc/>
    protected override string GetLogString(IInteractionContext context)
        => $"Primary Entry Point Command: \"{base.ToString()}\" for {context.User} in {context.Channel}";
}
