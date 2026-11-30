
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServiceTierTokenPrices
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cents_per_input_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CentsPerInputToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cents_per_output_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CentsPerOutputToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cents_per_cached_input_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CentsPerCachedInputToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierTokenPrices" /> class.
        /// </summary>
        /// <param name="centsPerInputToken"></param>
        /// <param name="centsPerOutputToken"></param>
        /// <param name="centsPerCachedInputToken"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceTierTokenPrices(
            double centsPerInputToken,
            double centsPerOutputToken,
            double centsPerCachedInputToken)
        {
            this.CentsPerInputToken = centsPerInputToken;
            this.CentsPerOutputToken = centsPerOutputToken;
            this.CentsPerCachedInputToken = centsPerCachedInputToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceTierTokenPrices" /> class.
        /// </summary>
        public ServiceTierTokenPrices()
        {
        }

    }
}