
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class Me
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Uid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_verified")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EmailVerified { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_setup")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool AccountSetup { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("require_email_verified")]
        public bool? RequireEmailVerified { get; set; }

        /// <summary>
        /// Name that is used to identifythe account on the website
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// Authentication provider, e.g. 'github'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("picture")]
        public string? Picture { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_admin")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsAdmin { get; set; }

        /// <summary>
        /// Whether the user may use the hosted-agents feature (admins, plus the AGENTS_ACCESS_UIDS allowlist)<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_access_agents")]
        public bool? CanAccessAgents { get; set; }

        /// <summary>
        /// Whether the user may use the sandboxes feature (available to all users)<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_access_sandboxes")]
        public bool? CanAccessSandboxes { get; set; }

        /// <summary>
        /// Personal name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// First name of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("first_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FirstName { get; set; }

        /// <summary>
        /// Last name of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string LastName { get; set; }

        /// <summary>
        /// Country of the user
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("country")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Country { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_business_account")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsBusinessAccount { get; set; }

        /// <summary>
        /// Company name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("company")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Company { get; set; }

        /// <summary>
        /// Company website address
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("website")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Website { get; set; }

        /// <summary>
        /// Job title of the user, e.g. 'Software Engineer'
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        /// UID of the team root account, or the account's own uid outside a team
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("root_uid")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RootUid { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_team_account")]
        public bool? IsTeamAccount { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_team_owner")]
        public bool? IsTeamOwner { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_role")]
        public string? TeamRole { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_display_name")]
        public string? TeamDisplayName { get; set; }

        /// <summary>
        /// False when the team owner is a deepinfra account with an unverified email, which blocks team invites; null outside a team
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("team_owner_email_verified")]
        public bool? TeamOwnerEmailVerified { get; set; }

        /// <summary>
        /// True when an unverified email refuses this account everything but verification<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_verification_blocked")]
        public bool? EmailVerificationBlocked { get; set; }

        /// <summary>
        /// Whose unverified email blocks the account: its own or its team owner's
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email_verification_blocked_by")]
        public global::DeepInfra.MeEmailVerificationBlockedBy? EmailVerificationBlockedBy { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_team_upgrade_enabled")]
        public bool? IsTeamUpgradeEnabled { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("vercel_connection")]
        public global::DeepInfra.MeVercelConnection? VercelConnection { get; set; }

        /// <summary>
        /// Whether a Google account is linked<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("google_linked")]
        public bool? GoogleLinked { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mfa_enabled")]
        public bool? MfaEnabled { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mfa_available")]
        public bool? MfaAvailable { get; set; }

        /// <summary>
        /// Frontend should route the user into the post-signup account-details form<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("show_signup_form")]
        public bool? ShowSignupForm { get; set; }

        /// <summary>
        /// Whether the account accepts marketing emails; null until the account makes a choice
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("marketing_emails")]
        public bool? MarketingEmails { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checklist")]
        public global::DeepInfra.Checklist? Checklist { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Me" /> class.
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="emailVerified"></param>
        /// <param name="accountSetup"></param>
        /// <param name="displayName">
        /// Name that is used to identifythe account on the website
        /// </param>
        /// <param name="provider">
        /// Authentication provider, e.g. 'github'
        /// </param>
        /// <param name="isAdmin"></param>
        /// <param name="name">
        /// Personal name
        /// </param>
        /// <param name="firstName">
        /// First name of the user
        /// </param>
        /// <param name="lastName">
        /// Last name of the user
        /// </param>
        /// <param name="country">
        /// Country of the user
        /// </param>
        /// <param name="isBusinessAccount"></param>
        /// <param name="company">
        /// Company name
        /// </param>
        /// <param name="website">
        /// Company website address
        /// </param>
        /// <param name="title">
        /// Job title of the user, e.g. 'Software Engineer'
        /// </param>
        /// <param name="rootUid">
        /// UID of the team root account, or the account's own uid outside a team
        /// </param>
        /// <param name="email"></param>
        /// <param name="requireEmailVerified">
        /// Default Value: false
        /// </param>
        /// <param name="picture"></param>
        /// <param name="canAccessAgents">
        /// Whether the user may use the hosted-agents feature (admins, plus the AGENTS_ACCESS_UIDS allowlist)<br/>
        /// Default Value: false
        /// </param>
        /// <param name="canAccessSandboxes">
        /// Whether the user may use the sandboxes feature (available to all users)<br/>
        /// Default Value: true
        /// </param>
        /// <param name="isTeamAccount">
        /// Default Value: false
        /// </param>
        /// <param name="isTeamOwner">
        /// Default Value: false
        /// </param>
        /// <param name="teamRole"></param>
        /// <param name="teamDisplayName"></param>
        /// <param name="teamOwnerEmailVerified">
        /// False when the team owner is a deepinfra account with an unverified email, which blocks team invites; null outside a team
        /// </param>
        /// <param name="emailVerificationBlocked">
        /// True when an unverified email refuses this account everything but verification<br/>
        /// Default Value: false
        /// </param>
        /// <param name="emailVerificationBlockedBy">
        /// Whose unverified email blocks the account: its own or its team owner's
        /// </param>
        /// <param name="isTeamUpgradeEnabled">
        /// Default Value: true
        /// </param>
        /// <param name="vercelConnection"></param>
        /// <param name="googleLinked">
        /// Whether a Google account is linked<br/>
        /// Default Value: false
        /// </param>
        /// <param name="mfaEnabled">
        /// Default Value: false
        /// </param>
        /// <param name="mfaAvailable">
        /// Default Value: false
        /// </param>
        /// <param name="showSignupForm">
        /// Frontend should route the user into the post-signup account-details form<br/>
        /// Default Value: false
        /// </param>
        /// <param name="marketingEmails">
        /// Whether the account accepts marketing emails; null until the account makes a choice
        /// </param>
        /// <param name="checklist"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Me(
            string uid,
            bool emailVerified,
            bool accountSetup,
            string displayName,
            string provider,
            bool isAdmin,
            string name,
            string firstName,
            string lastName,
            string country,
            bool isBusinessAccount,
            string company,
            string website,
            string title,
            string rootUid,
            string? email,
            bool? requireEmailVerified,
            string? picture,
            bool? canAccessAgents,
            bool? canAccessSandboxes,
            bool? isTeamAccount,
            bool? isTeamOwner,
            string? teamRole,
            string? teamDisplayName,
            bool? teamOwnerEmailVerified,
            bool? emailVerificationBlocked,
            global::DeepInfra.MeEmailVerificationBlockedBy? emailVerificationBlockedBy,
            bool? isTeamUpgradeEnabled,
            global::DeepInfra.MeVercelConnection? vercelConnection,
            bool? googleLinked,
            bool? mfaEnabled,
            bool? mfaAvailable,
            bool? showSignupForm,
            bool? marketingEmails,
            global::DeepInfra.Checklist? checklist)
        {
            this.Uid = uid ?? throw new global::System.ArgumentNullException(nameof(uid));
            this.Email = email;
            this.EmailVerified = emailVerified;
            this.AccountSetup = accountSetup;
            this.RequireEmailVerified = requireEmailVerified;
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.Picture = picture;
            this.IsAdmin = isAdmin;
            this.CanAccessAgents = canAccessAgents;
            this.CanAccessSandboxes = canAccessSandboxes;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.FirstName = firstName ?? throw new global::System.ArgumentNullException(nameof(firstName));
            this.LastName = lastName ?? throw new global::System.ArgumentNullException(nameof(lastName));
            this.Country = country ?? throw new global::System.ArgumentNullException(nameof(country));
            this.IsBusinessAccount = isBusinessAccount;
            this.Company = company ?? throw new global::System.ArgumentNullException(nameof(company));
            this.Website = website ?? throw new global::System.ArgumentNullException(nameof(website));
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.RootUid = rootUid ?? throw new global::System.ArgumentNullException(nameof(rootUid));
            this.IsTeamAccount = isTeamAccount;
            this.IsTeamOwner = isTeamOwner;
            this.TeamRole = teamRole;
            this.TeamDisplayName = teamDisplayName;
            this.TeamOwnerEmailVerified = teamOwnerEmailVerified;
            this.EmailVerificationBlocked = emailVerificationBlocked;
            this.EmailVerificationBlockedBy = emailVerificationBlockedBy;
            this.IsTeamUpgradeEnabled = isTeamUpgradeEnabled;
            this.VercelConnection = vercelConnection;
            this.GoogleLinked = googleLinked;
            this.MfaEnabled = mfaEnabled;
            this.MfaAvailable = mfaAvailable;
            this.ShowSignupForm = showSignupForm;
            this.MarketingEmails = marketingEmails;
            this.Checklist = checklist;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Me" /> class.
        /// </summary>
        public Me()
        {
        }

    }
}