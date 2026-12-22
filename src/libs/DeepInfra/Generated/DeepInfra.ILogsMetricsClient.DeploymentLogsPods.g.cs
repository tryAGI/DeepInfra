#nullable enable

namespace DeepInfra
{
    public partial interface ILogsMetricsClient
    {
        /// <summary>
        /// Deployment Logs Pods<br/>
        /// List the pods a deployment's logs cover, the only ones `/v1/deployment_logs/query` reads: those running now (`live`), and those that logged in about the last 24 hours. The 24 hours are approximate: a pod that stopped some hours earlier can still be listed.
        /// </summary>
        /// <param name="deployId">
        /// the deploy id to list the pods of
        /// </param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.DeploymentLogPodsOut> DeploymentLogsPodsAsync(
            string deployId,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deployment Logs Pods<br/>
        /// List the pods a deployment's logs cover, the only ones `/v1/deployment_logs/query` reads: those running now (`live`), and those that logged in about the last 24 hours. The 24 hours are approximate: a pod that stopped some hours earlier can still be listed.
        /// </summary>
        /// <param name="deployId">
        /// the deploy id to list the pods of
        /// </param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.DeploymentLogPodsOut>> DeploymentLogsPodsAsResponseAsync(
            string deployId,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}