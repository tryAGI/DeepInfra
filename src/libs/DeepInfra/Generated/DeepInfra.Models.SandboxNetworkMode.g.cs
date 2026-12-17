
#nullable enable

namespace DeepInfra
{
    /// <summary>
    /// Listed from the widest to the narrowest.
    /// </summary>
    public enum SandboxNetworkMode
    {
        /// <summary>
        ///
        /// </summary>
        Allowlist,
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Public,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxNetworkModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxNetworkMode value)
        {
            return value switch
            {
                SandboxNetworkMode.Allowlist => "allowlist",
                SandboxNetworkMode.Blocked => "blocked",
                SandboxNetworkMode.Public => "public",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxNetworkMode? ToEnum(string value)
        {
            return value switch
            {
                "allowlist" => SandboxNetworkMode.Allowlist,
                "blocked" => SandboxNetworkMode.Blocked,
                "public" => SandboxNetworkMode.Public,
                _ => null,
            };
        }
    }
}