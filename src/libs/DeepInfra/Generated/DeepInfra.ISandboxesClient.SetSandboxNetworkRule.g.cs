#nullable enable

namespace DeepInfra
{
    public partial interface ISandboxesClient
    {
        /// <summary>
        /// Set Sandbox Network Rule<br/>
        /// Change what a running or a stopped sandbox reaches. For a running sandbox the call waits up to 10 seconds for its node: `status` is `applied` once the node enforces the rule, and `pending` until then, when either rule may be in force. Repeat the call to wait again.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.SandboxNetworkOut> SetSandboxNetworkRuleAsync(
            string sandboxId,

            global::DeepInfra.SandboxNetworkIn request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Sandbox Network Rule<br/>
        /// Change what a running or a stopped sandbox reaches. For a running sandbox the call waits up to 10 seconds for its node: `status` is `applied` once the node enforces the rule, and `pending` until then, when either rule may be in force. Repeat the call to wait again.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.SandboxNetworkOut>> SetSandboxNetworkRuleAsResponseAsync(
            string sandboxId,

            global::DeepInfra.SandboxNetworkIn request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Set Sandbox Network Rule<br/>
        /// Change what a running or a stopped sandbox reaches. For a running sandbox the call waits up to 10 seconds for its node: `status` is `applied` once the node enforces the rule, and `pending` until then, when either rule may be in force. Repeat the call to wait again.
        /// </summary>
        /// <param name="sandboxId"></param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="mode">
        /// What the sandbox reaches: `public` is the internet, `allowlist` is the hosts in `allow` and DNS, `blocked` is nothing.
        /// </param>
        /// <param name="allow">
        /// The hosts an `allowlist` rule reaches. For now it must be exactly ["api.deepinfra.com"]; other modes take no list.
        /// </param>
        /// <param name="status">
        /// Ignored. A `network` object read from the API carries it and can be sent back as it is.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.SandboxNetworkOut> SetSandboxNetworkRuleAsync(
            string sandboxId,
            global::DeepInfra.SandboxNetworkMode mode,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::System.Collections.Generic.IList<string>? allow = default,
            global::DeepInfra.SandboxNetworkStatus? status = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}