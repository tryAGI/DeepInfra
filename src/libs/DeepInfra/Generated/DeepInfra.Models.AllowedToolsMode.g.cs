
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public enum AllowedToolsMode
    {
        /// <summary>
        ///
        /// </summary>
        Auto,
        /// <summary>
        ///
        /// </summary>
        Required,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AllowedToolsModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AllowedToolsMode value)
        {
            return value switch
            {
                AllowedToolsMode.Auto => "auto",
                AllowedToolsMode.Required => "required",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AllowedToolsMode? ToEnum(string value)
        {
            return value switch
            {
                "auto" => AllowedToolsMode.Auto,
                "required" => AllowedToolsMode.Required,
                _ => null,
            };
        }
    }
}