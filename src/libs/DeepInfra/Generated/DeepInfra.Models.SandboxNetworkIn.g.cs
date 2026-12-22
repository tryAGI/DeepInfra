
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxNetworkIn
    {
        /// <summary>
        /// What the sandbox reaches: `public` is the internet, `allowlist` is the hosts in `allow` and DNS, `blocked` is nothing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.SandboxNetworkModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.SandboxNetworkMode Mode { get; set; }

        /// <summary>
        /// The hosts an `allowlist` rule reaches. For now it must be exactly ["api.deepinfra.com"]; other modes take no list.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow")]
        public global::System.Collections.Generic.IList<string>? Allow { get; set; }

        /// <summary>
        /// Ignored. A `network` object read from the API carries it and can be sent back as it is.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public global::DeepInfra.SandboxNetworkStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkIn" /> class.
        /// </summary>
        /// <param name="mode">
        /// What the sandbox reaches: `public` is the internet, `allowlist` is the hosts in `allow` and DNS, `blocked` is nothing.
        /// </param>
        /// <param name="allow">
        /// The hosts an `allowlist` rule reaches. For now it must be exactly ["api.deepinfra.com"]; other modes take no list.
        /// </param>
        /// <param name="status">
        /// Ignored. A `network` object read from the API carries it and can be sent back as it is.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxNetworkIn(
            global::DeepInfra.SandboxNetworkMode mode,
            global::System.Collections.Generic.IList<string>? allow,
            global::DeepInfra.SandboxNetworkStatus? status)
        {
            this.Mode = mode;
            this.Allow = allow;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkIn" /> class.
        /// </summary>
        public SandboxNetworkIn()
        {
        }

    }
}