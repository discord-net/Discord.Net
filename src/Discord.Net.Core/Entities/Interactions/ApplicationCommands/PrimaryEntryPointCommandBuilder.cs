using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Discord
{
    /// <summary>
    ///     Represents a class used to build primary entry point commands.
    /// </summary>
    public class PrimaryEntryPointCommandBuilder
    {
        /// <summary>
        ///     Gets or sets the name of this command.
        /// </summary>
        public string Name
        {
            get;
            set
            {
                SlashCommandBuilder.EnsureValidCommandName(value);
                field = value;
            }
        }

        /// <summary>
        ///     Gets or sets the description of this command.
        /// </summary>
        public string Description
        {
            get;
            set
            {
                SlashCommandBuilder.EnsureValidCommandDescription(value);
                field = value;
            }
        }

        /// <summary>
        ///     Gets the localization dictionary for the name field of this command.
        /// </summary>
        public IReadOnlyDictionary<string, string> NameLocalizations => _nameLocalizations;

        /// <summary>
        ///     Gets the localization dictionary for the description field of this command.
        /// </summary>
        public IReadOnlyDictionary<string, string> DescriptionLocalizations => _descriptionLocalizations;

        /// <summary>
        ///     Gets or sets how this command is handled.
        /// </summary>
        public EntrypointCommandHandlerType? HandlerType { get; set; }

        /// <summary>
        ///     Gets or sets whether this command is enabled by default when the app is added to a guild.
        /// </summary>
        public bool IsDefaultPermission { get; set; } = true;

        /// <summary>
        ///     Gets or sets whether or not this command can be used in DMs.
        /// </summary>
        [Obsolete("This property will be deprecated soon. Configure with ContextTypes instead.")]
        public bool IsDMEnabled { get; set; } = true;

        /// <summary>
        ///     Gets or sets whether this command is age restricted.
        /// </summary>
        public bool IsNsfw { get; set; }

        /// <summary>
        ///     Gets or sets the default member permissions required to use this command.
        /// </summary>
        public GuildPermission? DefaultMemberPermissions { get; set; }

        /// <summary>
        ///     Gets or sets the installation methods for this command.
        /// </summary>
        public HashSet<ApplicationIntegrationType> IntegrationTypes { get; set; }

        /// <summary>
        ///     Gets or sets the contexts this command can be executed in.
        /// </summary>
        public HashSet<InteractionContextType> ContextTypes { get; set; }

        private Dictionary<string, string> _nameLocalizations;
        private Dictionary<string, string> _descriptionLocalizations;

        /// <summary>
        ///     Builds the current builder into a <see cref="PrimaryEntryPointCommandProperties"/> class.
        /// </summary>
        public PrimaryEntryPointCommandProperties Build()
        {
            Preconditions.NotNullOrEmpty(Name, nameof(Name));
            Preconditions.NotNullOrEmpty(Description, nameof(Description));

            return new PrimaryEntryPointCommandProperties
            {
                Name = Name,
                Description = Description,
                NameLocalizations = _nameLocalizations,
                DescriptionLocalizations = _descriptionLocalizations,
                HandlerType = HandlerType ?? Optional<EntrypointCommandHandlerType>.Unspecified,
                IsDefaultPermission = IsDefaultPermission,
#pragma warning disable CS0618 // Type or member is obsolete
                IsDMEnabled = IsDMEnabled,
#pragma warning restore CS0618 // Type or member is obsolete
                IsNsfw = IsNsfw,
                DefaultMemberPermissions = DefaultMemberPermissions ?? Optional<GuildPermission>.Unspecified,
                IntegrationTypes = IntegrationTypes ?? Optional<HashSet<ApplicationIntegrationType>>.Unspecified,
                ContextTypes = ContextTypes ?? Optional<HashSet<InteractionContextType>>.Unspecified
            };
        }

        /// <summary>
        ///     Sets the name of this command.
        /// </summary>
        public PrimaryEntryPointCommandBuilder WithName(string name)
        {
            Name = name;
            return this;
        }

        /// <summary>
        ///     Sets the description of this command.
        /// </summary>
        public PrimaryEntryPointCommandBuilder WithDescription(string description)
        {
            Description = description;
            return this;
        }

        /// <summary>
        ///     Sets the name localization dictionary for this command.
        /// </summary>
        public PrimaryEntryPointCommandBuilder WithNameLocalizations(IDictionary<string, string> nameLocalizations)
        {
            if (nameLocalizations is null)
                throw new ArgumentNullException(nameof(nameLocalizations));

            foreach (var (locale, name) in nameLocalizations)
            {
                EnsureValidLocale(locale);
                SlashCommandBuilder.EnsureValidCommandName(name);
            }

            _nameLocalizations = new Dictionary<string, string>(nameLocalizations);
            return this;
        }

        /// <summary>
        ///     Sets the description localization dictionary for this command.
        /// </summary>
        public PrimaryEntryPointCommandBuilder WithDescriptionLocalizations(IDictionary<string, string> descriptionLocalizations)
        {
            if (descriptionLocalizations is null)
                throw new ArgumentNullException(nameof(descriptionLocalizations));

            foreach (var (locale, description) in descriptionLocalizations)
            {
                EnsureValidLocale(locale);
                SlashCommandBuilder.EnsureValidCommandDescription(description);
            }

            _descriptionLocalizations = new Dictionary<string, string>(descriptionLocalizations);
            return this;
        }

        /// <summary>
        ///     Adds a localized name for this command.
        /// </summary>
        public PrimaryEntryPointCommandBuilder AddNameLocalization(string locale, string name)
        {
            EnsureValidLocale(locale);
            SlashCommandBuilder.EnsureValidCommandName(name);

            _nameLocalizations ??= new();
            _nameLocalizations.Add(locale, name);
            return this;
        }

        /// <summary>
        ///     Adds a localized description for this command.
        /// </summary>
        public PrimaryEntryPointCommandBuilder AddDescriptionLocalization(string locale, string description)
        {
            EnsureValidLocale(locale);
            SlashCommandBuilder.EnsureValidCommandDescription(description);

            _descriptionLocalizations ??= new();
            _descriptionLocalizations.Add(locale, description);
            return this;
        }

        private static void EnsureValidLocale(string locale)
        {
            if (!Regex.IsMatch(locale, @"^\w{2,3}(?:-[\w-]{2,})?$"))
                throw new ArgumentException($"Invalid locale: {locale}", nameof(locale));
        }

        /// <summary>
        ///     Sets whether or not this command can be used in DMs.
        /// </summary>
        [Obsolete("This method will be deprecated soon. Configure using WithContextTypes instead.")]
        public PrimaryEntryPointCommandBuilder WithDMPermission(bool permission)
        {
            IsDMEnabled = permission;
            return this;
        }

        /// <summary>
        ///     Sets how this command is handled.
        /// </summary>
        public PrimaryEntryPointCommandBuilder WithHandler(EntrypointCommandHandlerType handler)
        {
            HandlerType = handler;
            return this;
        }
    }
}
