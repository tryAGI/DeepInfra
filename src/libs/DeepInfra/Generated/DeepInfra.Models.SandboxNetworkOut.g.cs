
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxNetworkOut
    {
        /// <summary>
        /// Listed from the widest to the narrowest.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.SandboxNetworkModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.SandboxNetworkMode Mode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allow")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Allow { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkOut" /> class.
        /// </summary>
        /// <param name="mode">
        /// Listed from the widest to the narrowest.
        /// </param>
        /// <param name="allow"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxNetworkOut(
            global::DeepInfra.SandboxNetworkMode mode,
            global::System.Collections.Generic.IList<string> allow)
        {
            this.Mode = mode;
            this.Allow = allow ?? throw new global::System.ArgumentNullException(nameof(allow));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxNetworkOut" /> class.
        /// </summary>
        public SandboxNetworkOut()
        {
        }

    }
}