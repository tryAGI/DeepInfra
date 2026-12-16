#nullable enable

namespace DeepInfra
{
    public partial interface ILogsMetricsClient
    {
        /// <summary>
        /// Deployment Logs Pods<br/>
        /// List the pods with log streams for a deployment in the period.<br/>
        /// * `from` defaults to the deployment's creation, `to` to now; a later `to` counts as now.<br/>
        /// * Logs are kept for about 7 days; pods that logged only before that are not listed.
        /// </summary>
        /// <param name="deployId">
        /// the deploy id to list the pods of
        /// </param>
        /// <param name="from">
        /// start of period, in fractional seconds since unix epoch (default: the deployment's creation)
        /// </param>
        /// <param name="to">
        /// end of period, in fractional seconds since unix epoch (default: now)
        /// </param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.DeploymentLogPodsOut> DeploymentLogsPodsAsync(
            string deployId,
            string? from = default,
            string? to = default,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deployment Logs Pods<br/>
        /// List the pods with log streams for a deployment in the period.<br/>
        /// * `from` defaults to the deployment's creation, `to` to now; a later `to` counts as now.<br/>
        /// * Logs are kept for about 7 days; pods that logged only before that are not listed.
        /// </summary>
        /// <param name="deployId">
        /// the deploy id to list the pods of
        /// </param>
        /// <param name="from">
        /// start of period, in fractional seconds since unix epoch (default: the deployment's creation)
        /// </param>
        /// <param name="to">
        /// end of period, in fractional seconds since unix epoch (default: now)
        /// </param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.DeploymentLogPodsOut>> DeploymentLogsPodsAsResponseAsync(
            string deployId,
            string? from = default,
            string? to = default,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}