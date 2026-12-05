using System;
using System.Reflection;

namespace Discord.Interactions
{
    /// <summary>
    ///     Creates a primary entry point application command for launching an Activity.
    /// </summary>
    /// <remarks>
    ///     The decorated method must not declare parameters. It can access the interaction through the module context.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class EntrypointCommandAttribute : Attribute
    {
        /// <summary>
        ///     Gets the name of this command.
        /// </summary>
        public string Name { get; }

        /// <summary>
        ///     Gets the run mode this command gets executed with.
        /// </summary>
        public RunMode RunMode { get; }

        /// <summary>
        ///     Gets the description of this command.
        /// </summary>
        public string Description { get; }

        /// <summary>
        ///     Gets how this command is handled.
        /// </summary>
        public EntrypointCommandHandlerType HandlerType { get; }

        /// <summary>
        ///     Registers a method as a primary entry point command.
        /// </summary>
        /// <param name="name">The name of the command.</param>
        /// <param name="description">The description of the command.</param>
        /// <param name="handlerType">How this command is handled.</param>
        /// <param name="runMode">The run mode this command gets executed with.</param>
        public EntrypointCommandAttribute(string name, string description,
            EntrypointCommandHandlerType handlerType = EntrypointCommandHandlerType.AppHandler, RunMode runMode = RunMode.Default)
        {
            Name = name;
            Description = description;
            HandlerType = handlerType;
            RunMode = runMode;
        }

        internal void CheckMethodDefinition(MethodInfo methodInfo)
        {
            if (methodInfo.GetParameters().Length != 0)
                throw new InvalidOperationException("Primary entry point commands cannot have parameters.");
        }
    }
}
