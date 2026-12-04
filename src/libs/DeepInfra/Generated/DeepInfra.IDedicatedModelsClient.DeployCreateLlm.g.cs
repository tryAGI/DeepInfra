#nullable enable

namespace DeepInfra
{
    public partial interface IDedicatedModelsClient
    {
        /// <summary>
        /// Deploy Create Llm
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.DeploymentOut> DeployCreateLlmAsync(

            global::DeepInfra.DeployLLMIn request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deploy Create Llm
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.DeploymentOut>> DeployCreateLlmAsResponseAsync(

            global::DeepInfra.DeployLLMIn request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deploy Create Llm
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="modelName">
        /// model name for deepinfra (username/mode-name format)
        /// </param>
        /// <param name="gpu">
        /// The type of GPU the deployment is running on.
        /// </param>
        /// <param name="numGpus">
        /// Number of GPUs used by one instance<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="hf">
        /// Custom weights; temporarily not accepted (422). Use base_model.
        /// </param>
        /// <param name="baseModel">
        /// Base public model
        /// </param>
        /// <param name="containerImage">
        /// Docker image for the deployment: vllm/vllm-openai:latest or an x86 release tag (e.g. vllm/vllm-openai:v0.34.0). nightly is not accepted. The tag is resolved to its digest once, when the deployment is created, and the deployment keeps running that image.
        /// </param>
        /// <param name="settings"></param>
        /// <param name="extraArgs">
        /// No longer accepted: a non-empty value is rejected. Use standard_args or preset_id.
        /// </param>
        /// <param name="standardArgs">
        /// Engine tuning knobs. Values are validated on submission; unsupported or out-of-range values are rejected. Unset knobs use the model/engine defaults.
        /// </param>
        /// <param name="presetId">
        /// Apply a stored preset by id. A non-empty standard_args in this request replaces the preset's whole standard_args.
        /// </param>
        /// <param name="templateName">
        /// Admins only: build the deployment from this template version (di-tpl/&lt;lineage&gt;-v&lt;N&gt;) of base_model, promoted or not.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.DeploymentOut> DeployCreateLlmAsync(
            string modelName,
            global::DeepInfra.DeployGPUs gpu,
            string? xiApiKey = default,
            string? xApiKey = default,
            int? numGpus = default,
            global::DeepInfra.HFWeights? hf = default,
            string? baseModel = default,
            string? containerImage = default,
            global::DeepInfra.ScaleSettings? settings = default,
            global::System.Collections.Generic.IList<string>? extraArgs = default,
            global::DeepInfra.StandardArgs? standardArgs = default,
            string? presetId = default,
            string? templateName = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}