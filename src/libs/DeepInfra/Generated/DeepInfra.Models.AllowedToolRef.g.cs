
#nullable enable

namespace DeepInfra
{
    /// <summary>
    /// A function by name, in the Chat shape {"function": {"name"}} or the Responses shape {"name"}.
    /// </summary>
    public sealed partial class AllowedToolRef
    {
        /// <summary>
        /// Default Value: function
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("function")]
        public global::DeepInfra.ToolChoiceFunctionName? Function { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedToolRef" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: function
        /// </param>
        /// <param name="function"></param>
        /// <param name="name"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AllowedToolRef(
            string? type,
            global::DeepInfra.ToolChoiceFunctionName? function,
            string? name)
        {
            this.Type = type;
            this.Function = function;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedToolRef" /> class.
        /// </summary>
        public AllowedToolRef()
        {
        }

    }
}