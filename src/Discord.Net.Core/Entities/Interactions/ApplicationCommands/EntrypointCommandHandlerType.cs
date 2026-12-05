namespace Discord;

/// <summary>
///     Represents the handler types for primary entry point commands.
/// </summary>
public enum EntrypointCommandHandlerType
{
    /// <summary>
    ///     The application handles the interaction using an interaction token.
    /// </summary>
    AppHandler = 1,

    /// <summary>
    ///     Discord handles the interaction by launching an Activity without coordinating with the app.
    /// </summary>
    DiscordLaunchActivity = 2,
}
