#nullable enable

namespace DeepInfra
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Create Sandbox<br/>
        /// Create a new sandbox instance with the given plan and settings. The sandbox starts in CREATING state and transitions to RUNNING asynchronously.
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.SandboxCreateOut> CreateSandboxAsync(

            global::DeepInfra.SandboxCreateIn request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Sandbox<br/>
        /// Create a new sandbox instance with the given plan and settings. The sandbox starts in CREATING state and transitions to RUNNING asynchronously.
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.SandboxCreateOut>> CreateSandboxAsResponseAsync(

            global::DeepInfra.SandboxCreateIn request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Sandbox<br/>
        /// Create a new sandbox instance with the given plan and settings. The sandbox starts in CREATING state and transitions to RUNNING asynchronously.
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.SandboxCreateOut> CreateSandboxAsync(
            string? xiApiKey = default,
            string? xApiKey = default,
            string? plan = default,
            global::System.Collections.Generic.Dictionary<string, string>? tags = default,
            int? timeoutSeconds = default,
            string? image = default,
            global::DeepInfra.SandboxNetworkIn? network = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}