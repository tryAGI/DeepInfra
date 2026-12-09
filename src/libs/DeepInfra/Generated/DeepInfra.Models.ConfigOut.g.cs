
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConfigOut
    {
        /// <summary>
        /// Spending limit (in USD). Negative means no limit
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limit")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Limit { get; set; }

        /// <summary>
        /// Highest limit (in USD) the account may set itself, which also cannot remove it; null when any limit, or none, is allowed
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_limit")]
        public double? MaxLimit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigOut" /> class.
        /// </summary>
        /// <param name="limit">
        /// Spending limit (in USD). Negative means no limit
        /// </param>
        /// <param name="maxLimit">
        /// Highest limit (in USD) the account may set itself, which also cannot remove it; null when any limit, or none, is allowed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConfigOut(
            double limit,
            double? maxLimit)
        {
            this.Limit = limit;
            this.MaxLimit = maxLimit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigOut" /> class.
        /// </summary>
        public ConfigOut()
        {
        }

    }
}