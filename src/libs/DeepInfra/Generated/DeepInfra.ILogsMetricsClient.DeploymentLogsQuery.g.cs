#nullable enable

namespace DeepInfra
{
    public partial interface ILogsMetricsClient
    {
        /// <summary>
        /// Deployment Logs Query<br/>
        /// Query deployment logs.<br/>
        /// * Reads only the pods `/v1/deployment_logs/pods` lists: those running now, and those that logged in about the last 24 hours. The 24 hours are approximate: a pod that stopped some hours earlier can still be listed. Another `pod_name` is a 404.<br/>
        /// * Without timestamps (from/to) returns last `limit` messages (in the last 7 days).<br/>
        /// * With `from` only, returns first `limit` messages after `from` (inclusive).<br/>
        /// * With `to` only, returns last `limit` messages before `to` (inclusive).<br/>
        /// * With both `from` and `to`, return the first `limit` messages after `from`, but not later than `to`.<br/>
        /// * `from` and `to` should be no more than a month apart.
        /// </summary>
        /// <param name="deployId">
        /// the deploy id to get the logs from
        /// </param>
        /// <param name="podName">
        /// the pod name to get the logs from, one of those `/v1/deployment_logs/pods` lists
        /// </param>
        /// <param name="from">
        /// start of period, in fractional seconds since unix epoch (inclusive)
        /// </param>
        /// <param name="to">
        /// end of period, in fractional seconds since unix epoch (exclusive)
        /// </param>
        /// <param name="limit">
        /// how many items to return at most (default 100, in [1, 1000])<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.DeploymentLogQueryOut> DeploymentLogsQueryAsync(
            string deployId,
            string? podName = default,
            string? from = default,
            string? to = default,
            int? limit = default,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deployment Logs Query<br/>
        /// Query deployment logs.<br/>
        /// * Reads only the pods `/v1/deployment_logs/pods` lists: those running now, and those that logged in about the last 24 hours. The 24 hours are approximate: a pod that stopped some hours earlier can still be listed. Another `pod_name` is a 404.<br/>
        /// * Without timestamps (from/to) returns last `limit` messages (in the last 7 days).<br/>
        /// * With `from` only, returns first `limit` messages after `from` (inclusive).<br/>
        /// * With `to` only, returns last `limit` messages before `to` (inclusive).<br/>
        /// * With both `from` and `to`, return the first `limit` messages after `from`, but not later than `to`.<br/>
        /// * `from` and `to` should be no more than a month apart.
        /// </summary>
        /// <param name="deployId">
        /// the deploy id to get the logs from
        /// </param>
        /// <param name="podName">
        /// the pod name to get the logs from, one of those `/v1/deployment_logs/pods` lists
        /// </param>
        /// <param name="from">
        /// start of period, in fractional seconds since unix epoch (inclusive)
        /// </param>
        /// <param name="to">
        /// end of period, in fractional seconds since unix epoch (exclusive)
        /// </param>
        /// <param name="limit">
        /// how many items to return at most (default 100, in [1, 1000])<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.DeploymentLogQueryOut>> DeploymentLogsQueryAsResponseAsync(
            string deployId,
            string? podName = default,
            string? from = default,
            string? to = default,
            int? limit = default,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}