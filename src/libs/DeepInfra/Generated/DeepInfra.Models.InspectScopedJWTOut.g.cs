
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InspectScopedJWTOut
    {
        /// <summary>
        /// unix timestamp of when the token expires
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset ExpiresAt { get; set; }

        /// <summary>
        /// which models is the token limited to
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        public global::System.Collections.Generic.IList<string>? Models { get; set; }

        /// <summary>
        /// how much is the total spending limit set at creation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spending_limit")]
        public double? SpendingLimit { get; set; }

        /// <summary>
        /// how much of the spending limit (if any) is used, in USD
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("spending_current")]
        public double? SpendingCurrent { get; set; }

        /// <summary>
        /// unix timestamp of when the token was minted; null for tokens minted before it was recorded
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issued_at")]
        public int? IssuedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InspectScopedJWTOut" /> class.
        /// </summary>
        /// <param name="expiresAt">
        /// unix timestamp of when the token expires
        /// </param>
        /// <param name="models">
        /// which models is the token limited to
        /// </param>
        /// <param name="spendingLimit">
        /// how much is the total spending limit set at creation
        /// </param>
        /// <param name="spendingCurrent">
        /// how much of the spending limit (if any) is used, in USD
        /// </param>
        /// <param name="issuedAt">
        /// unix timestamp of when the token was minted; null for tokens minted before it was recorded
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InspectScopedJWTOut(
            global::System.DateTimeOffset expiresAt,
            global::System.Collections.Generic.IList<string>? models,
            double? spendingLimit,
            double? spendingCurrent,
            int? issuedAt)
        {
            this.ExpiresAt = expiresAt;
            this.Models = models;
            this.SpendingLimit = spendingLimit;
            this.SpendingCurrent = spendingCurrent;
            this.IssuedAt = issuedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InspectScopedJWTOut" /> class.
        /// </summary>
        public InspectScopedJWTOut()
        {
        }

    }
}