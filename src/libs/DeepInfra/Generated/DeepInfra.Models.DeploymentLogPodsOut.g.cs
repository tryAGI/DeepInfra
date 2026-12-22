
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeploymentLogPodsOut
    {
        /// <summary>
        /// names of the pods the deployment's logs cover, sorted: the live ones, and those that logged in about the last 24 hours
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pods")]
        public global::System.Collections.Generic.IList<string>? Pods { get; set; }

        /// <summary>
        /// names of the pods running now, sorted
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("live")]
        public global::System.Collections.Generic.IList<string>? Live { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentLogPodsOut" /> class.
        /// </summary>
        /// <param name="pods">
        /// names of the pods the deployment's logs cover, sorted: the live ones, and those that logged in about the last 24 hours
        /// </param>
        /// <param name="live">
        /// names of the pods running now, sorted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeploymentLogPodsOut(
            global::System.Collections.Generic.IList<string>? pods,
            global::System.Collections.Generic.IList<string>? live)
        {
            this.Pods = pods;
            this.Live = live;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeploymentLogPodsOut" /> class.
        /// </summary>
        public DeploymentLogPodsOut()
        {
        }

    }
}