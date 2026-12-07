
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public enum ApiTokenStatusEventOutAction
    {
        /// <summary>
        ///
        /// </summary>
        Disable,
        /// <summary>
        ///
        /// </summary>
        Enable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApiTokenStatusEventOutActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiTokenStatusEventOutAction value)
        {
            return value switch
            {
                ApiTokenStatusEventOutAction.Disable => "disable",
                ApiTokenStatusEventOutAction.Enable => "enable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiTokenStatusEventOutAction? ToEnum(string value)
        {
            return value switch
            {
                "disable" => ApiTokenStatusEventOutAction.Disable,
                "enable" => ApiTokenStatusEventOutAction.Enable,
                _ => null,
            };
        }
    }
}