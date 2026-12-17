
#nullable enable

namespace DeepInfra
{
    /// <summary>
    /// Moonshot/DeepSeek/GLM-style thinking switch: {"type": "enabled"|"disabled", "budget_tokens": N}. disabled is the same as reasoning_effort=none.
    /// </summary>
    public sealed partial class OpenAIChatCompletionsInThinking
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}