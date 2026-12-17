
#nullable enable

namespace DeepInfra
{
    /// <summary>
    /// OpenAI's allowed_tools tool_choice: restricts the callable tools to a subset of `tools`.
    /// </summary>
    public sealed partial class AllowedToolsChoice
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"allowed_tools"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "allowed_tools";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_tools")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.AllowedTools AllowedTools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedToolsChoice" /> class.
        /// </summary>
        /// <param name="allowedTools"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AllowedToolsChoice(
            global::DeepInfra.AllowedTools allowedTools,
            string type = "allowed_tools")
        {
            this.Type = type;
            this.AllowedTools = allowedTools ?? throw new global::System.ArgumentNullException(nameof(allowedTools));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedToolsChoice" /> class.
        /// </summary>
        public AllowedToolsChoice()
        {
        }

        /// <summary>
        /// Creates a new <see cref="AllowedToolsChoice"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static AllowedToolsChoice FromAllowedTools(global::DeepInfra.AllowedTools allowedTools)
        {
            return new AllowedToolsChoice
            {
                AllowedTools = allowedTools,
            };
        }

    }
}