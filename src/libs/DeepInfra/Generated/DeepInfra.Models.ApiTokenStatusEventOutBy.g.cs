
#nullable enable

namespace DeepInfra
{
    /// <summary>
    /// who changed it: the account, or DeepInfra
    /// </summary>
    public enum ApiTokenStatusEventOutBy
    {
        /// <summary>
        /// the account, or DeepInfra
        /// </summary>
        Account,
        /// <summary>
        ///
        /// </summary>
        Deepinfra,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ApiTokenStatusEventOutByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiTokenStatusEventOutBy value)
        {
            return value switch
            {
                ApiTokenStatusEventOutBy.Account => "account",
                ApiTokenStatusEventOutBy.Deepinfra => "deepinfra",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiTokenStatusEventOutBy? ToEnum(string value)
        {
            return value switch
            {
                "account" => ApiTokenStatusEventOutBy.Account,
                "deepinfra" => ApiTokenStatusEventOutBy.Deepinfra,
                _ => null,
            };
        }
    }
}