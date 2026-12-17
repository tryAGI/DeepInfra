
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AllowedTools
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::DeepInfra.JsonConverters.AllowedToolsModeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.AllowedToolsMode Mode { get; set; }

        /// <summary>
        /// Tools the model may call; unlisted tools are removed. Omitted allows every tool in `tools`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::DeepInfra.AllowedToolRef>? Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedTools" /> class.
        /// </summary>
        /// <param name="mode"></param>
        /// <param name="tools">
        /// Tools the model may call; unlisted tools are removed. Omitted allows every tool in `tools`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AllowedTools(
            global::DeepInfra.AllowedToolsMode mode,
            global::System.Collections.Generic.IList<global::DeepInfra.AllowedToolRef>? tools)
        {
            this.Mode = mode;
            this.Tools = tools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedTools" /> class.
        /// </summary>
        public AllowedTools()
        {
        }

    }
}