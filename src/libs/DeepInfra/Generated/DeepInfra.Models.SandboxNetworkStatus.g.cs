
#nullable enable

namespace DeepInfra
{
    /// <summary>
    /// Whether the node confirmed the rule of a running sandbox.
    /// </summary>
    public enum SandboxNetworkStatus
    {
        /// <summary>
        ///
        /// </summary>
        Applied,
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxNetworkStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxNetworkStatus value)
        {
            return value switch
            {
                SandboxNetworkStatus.Applied => "applied",
                SandboxNetworkStatus.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxNetworkStatus? ToEnum(string value)
        {
            return value switch
            {
                "applied" => SandboxNetworkStatus.Applied,
                "pending" => SandboxNetworkStatus.Pending,
                _ => null,
            };
        }
    }
}