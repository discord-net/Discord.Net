namespace Discord
{
    /// <summary>
    ///     Represents a class used to create or modify primary entry point commands.
    /// </summary>
    public class PrimaryEntryPointCommandProperties : ApplicationCommandProperties
    {
        internal override ApplicationCommandType Type => ApplicationCommandType.PrimaryEntryPoint;

        /// <summary>
        ///     Gets or sets the description of this command.
        /// </summary>
        public Optional<string> Description { get; set; }

        /// <summary>
        ///     Gets or sets how this command is handled.
        /// </summary>
        public Optional<EntrypointCommandHandlerType> HandlerType { get; set; }

        internal PrimaryEntryPointCommandProperties() { }
    }
}
