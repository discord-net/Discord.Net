namespace Discord;

/// <summary>
///    Represents the types of application commands.
/// </summary>
public enum ApplicationCommandType : byte
{
    /// <summary>
    ///     A Slash command type.
    /// </summary>
    Slash = 1,

    /// <summary>
    ///     A Context Menu User command type.
    /// </summary>
    User = 2,

    /// <summary>
    ///     A Context Menu Message command type.
    /// </summary>
    Message = 3,

    /// <summary>
    /// A primary entry point for launching an Activity.
    /// </summary>
    PrimaryEntryPoint = 4,
}
