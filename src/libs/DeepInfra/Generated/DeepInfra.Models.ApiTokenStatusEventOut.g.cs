
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApiTokenStatusEventOut
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.ApiTokenStatusEventOutActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.ApiTokenStatusEventOutAction Action { get; set; }

        /// <summary>
        /// unix timestamp of the change
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("at")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.UnixTimestampJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTimeOffset At { get; set; }

        /// <summary>
        /// who changed it: the account, or DeepInfra
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("by")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.ApiTokenStatusEventOutByJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.ApiTokenStatusEventOutBy By { get; set; }

        /// <summary>
        /// why DeepInfra changed it; empty for the account's own changes
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiTokenStatusEventOut" /> class.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="at">
        /// unix timestamp of the change
        /// </param>
        /// <param name="by">
        /// who changed it: the account, or DeepInfra
        /// </param>
        /// <param name="reason">
        /// why DeepInfra changed it; empty for the account's own changes
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiTokenStatusEventOut(
            global::DeepInfra.ApiTokenStatusEventOutAction action,
            global::System.DateTimeOffset at,
            global::DeepInfra.ApiTokenStatusEventOutBy by,
            string? reason)
        {
            this.Action = action;
            this.At = at;
            this.By = by;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiTokenStatusEventOut" /> class.
        /// </summary>
        public ApiTokenStatusEventOut()
        {
        }

    }
}