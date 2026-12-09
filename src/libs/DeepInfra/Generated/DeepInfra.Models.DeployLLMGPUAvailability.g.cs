
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeployLLMGPUAvailability
    {
        /// <summary>
        /// A list of all provided GPUs configurations, including their price and wether they are available
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gpus")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::DeepInfra.GPUAvailabilityInfo> Gpus { get; set; }

        /// <summary>
        /// The base deploys from a fixed configuration: only the listed GPU configuration, min_instances equal to max_instances, and no standard_args, preset_id or container_image<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fixed_config")]
        public bool? FixedConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeployLLMGPUAvailability" /> class.
        /// </summary>
        /// <param name="gpus">
        /// A list of all provided GPUs configurations, including their price and wether they are available
        /// </param>
        /// <param name="fixedConfig">
        /// The base deploys from a fixed configuration: only the listed GPU configuration, min_instances equal to max_instances, and no standard_args, preset_id or container_image<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeployLLMGPUAvailability(
            global::System.Collections.Generic.IList<global::DeepInfra.GPUAvailabilityInfo> gpus,
            bool? fixedConfig)
        {
            this.Gpus = gpus ?? throw new global::System.ArgumentNullException(nameof(gpus));
            this.FixedConfig = fixedConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeployLLMGPUAvailability" /> class.
        /// </summary>
        public DeployLLMGPUAvailability()
        {
        }

    }
}