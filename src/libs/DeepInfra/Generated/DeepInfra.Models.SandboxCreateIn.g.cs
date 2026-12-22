
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxCreateIn
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan")]
        public string? Plan { get; set; }

        /// <summary>
        /// Key/value labels: at most 32 pairs, keys up to 64 bytes, values up to 256 bytes (UTF-8).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.Dictionary<string, string>? Tags { get; set; }

        /// <summary>
        /// Default Value: 0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeout_seconds")]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// Public container image to boot from instead of the default one, as [registry/]repository[:tag][@sha256:digest]; registries: docker.io, gcr.io, ghcr.io, mcr.microsoft.com, nvcr.io, public.ecr.aws, quay.io. It is pinned at create to the digest of its linux/amd64 manifest, which must be at most 4 GiB compressed, 20 GB unpacked and 127 layers, and must provide /bin/sh (busybox is enough). Commands run as root; its ENTRYPOINT and CMD are not run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("image")]
        public string? Image { get; set; }

        /// <summary>
        /// The sandbox's network rule. `PUT /v1/sandboxes/{sandbox_id}/network` changes it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("network")]
        public global::DeepInfra.SandboxNetworkIn? Network { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxCreateIn" /> class.
        /// </summary>
        /// <param name="plan"></param>
        /// <param name="tags">
        /// Key/value labels: at most 32 pairs, keys up to 64 bytes, values up to 256 bytes (UTF-8).
        /// </param>
        /// <param name="timeoutSeconds">
        /// Default Value: 0
        /// </param>
        /// <param name="image">
        /// Public container image to boot from instead of the default one, as [registry/]repository[:tag][@sha256:digest]; registries: docker.io, gcr.io, ghcr.io, mcr.microsoft.com, nvcr.io, public.ecr.aws, quay.io. It is pinned at create to the digest of its linux/amd64 manifest, which must be at most 4 GiB compressed, 20 GB unpacked and 127 layers, and must provide /bin/sh (busybox is enough). Commands run as root; its ENTRYPOINT and CMD are not run.
        /// </param>
        /// <param name="network">
        /// The sandbox's network rule. `PUT /v1/sandboxes/{sandbox_id}/network` changes it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxCreateIn(
            string? plan,
            global::System.Collections.Generic.Dictionary<string, string>? tags,
            int? timeoutSeconds,
            string? image,
            global::DeepInfra.SandboxNetworkIn? network)
        {
            this.Plan = plan;
            this.Tags = tags;
            this.TimeoutSeconds = timeoutSeconds;
            this.Image = image;
            this.Network = network;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxCreateIn" /> class.
        /// </summary>
        public SandboxCreateIn()
        {
        }

    }
}