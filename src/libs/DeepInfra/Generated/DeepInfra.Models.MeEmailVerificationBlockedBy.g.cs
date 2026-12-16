
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public enum MeEmailVerificationBlockedBy
    {
        /// <summary>
        ///
        /// </summary>
        Self,
        /// <summary>
        ///
        /// </summary>
        TeamOwner,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MeEmailVerificationBlockedByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MeEmailVerificationBlockedBy value)
        {
            return value switch
            {
                MeEmailVerificationBlockedBy.Self => "self",
                MeEmailVerificationBlockedBy.TeamOwner => "team_owner",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MeEmailVerificationBlockedBy? ToEnum(string value)
        {
            return value switch
            {
                "self" => MeEmailVerificationBlockedBy.Self,
                "team_owner" => MeEmailVerificationBlockedBy.TeamOwner,
                _ => null,
            };
        }
    }
}