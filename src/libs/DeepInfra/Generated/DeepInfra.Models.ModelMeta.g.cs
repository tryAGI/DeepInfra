
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ModelMeta
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("task")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Task { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan_id")]
        public string? PlanId { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("private")]
        public bool? Private { get; set; }

        /// <summary>
        /// bare-metal contract description, shown like on invoices
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contract")]
        public string? Contract { get; set; }

        /// <summary>
        /// licence-fee lines: who the fee is paid to, shown like on invoices
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("licensor")]
        public string? Licensor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelMeta" /> class.
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="modelName"></param>
        /// <param name="task"></param>
        /// <param name="planId"></param>
        /// <param name="private">
        /// Default Value: false
        /// </param>
        /// <param name="contract">
        /// bare-metal contract description, shown like on invoices
        /// </param>
        /// <param name="licensor">
        /// licence-fee lines: who the fee is paid to, shown like on invoices
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelMeta(
            string provider,
            string modelName,
            string task,
            string? planId,
            bool? @private,
            string? contract,
            string? licensor)
        {
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.ModelName = modelName ?? throw new global::System.ArgumentNullException(nameof(modelName));
            this.Task = task ?? throw new global::System.ArgumentNullException(nameof(task));
            this.PlanId = planId;
            this.Private = @private;
            this.Contract = contract;
            this.Licensor = licensor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelMeta" /> class.
        /// </summary>
        public ModelMeta()
        {
        }

    }
}