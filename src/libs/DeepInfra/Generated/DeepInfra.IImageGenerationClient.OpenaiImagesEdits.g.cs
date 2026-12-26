#nullable enable

namespace DeepInfra
{
    public partial interface IImageGenerationClient
    {
        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.OpenAIImagesOut> OpenaiImagesEditsAsync(

            global::DeepInfra.BodyOpenaiImagesEditsV1ImagesEditsPost request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.OpenAIImagesOut>> OpenaiImagesEditsAsResponseAsync(

            global::DeepInfra.BodyOpenaiImagesEditsV1ImagesEditsPost request,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="image"></param>
        /// <param name="imagename"></param>
        /// <param name="inp"></param>
        /// <param name="prompt"></param>
        /// <param name="model"></param>
        /// <param name="responseFormat"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.OpenAIImagesOut> OpenaiImagesEditsAsync(
            byte[] image,
            string imagename,
            string prompt,
            string model,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.OpenAIImagesEditsIn? inp = default,
            global::DeepInfra.OpenAIImagesResponseFormat? responseFormat = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="image">
        /// The stream to send as the multipart 'image' file part.
        /// </param>
        /// <param name="imagename"></param>
        /// <param name="inp"></param>
        /// <param name="prompt"></param>
        /// <param name="model"></param>
        /// <param name="responseFormat"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.OpenAIImagesOut> OpenaiImagesEditsAsync(
            global::System.IO.Stream image,
            string imagename,
            string prompt,
            string model,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.OpenAIImagesEditsIn? inp = default,
            global::DeepInfra.OpenAIImagesResponseFormat? responseFormat = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="image">
        /// The stream to send as the multipart 'image' file part.
        /// </param>
        /// <param name="imagename"></param>
        /// <param name="inp"></param>
        /// <param name="prompt"></param>
        /// <param name="model"></param>
        /// <param name="responseFormat"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.AutoSDKHttpResponse<global::DeepInfra.OpenAIImagesOut>> OpenaiImagesEditsAsResponseAsync(
            global::System.IO.Stream image,
            string imagename,
            string prompt,
            string model,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.OpenAIImagesEditsIn? inp = default,
            global::DeepInfra.OpenAIImagesResponseFormat? responseFormat = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="image">
        /// The memory to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename"></param>
        /// <param name="inp"></param>
        /// <param name="prompt"></param>
        /// <param name="model"></param>
        /// <param name="responseFormat"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.OpenAIImagesOut> OpenaiImagesEditsAsync(
            global::System.ReadOnlyMemory<byte> image,
            string imagename,
            string prompt,
            string model,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.OpenAIImagesEditsIn? inp = default,
            global::DeepInfra.OpenAIImagesResponseFormat? responseFormat = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Openai Images Edits<br/>
        /// Edit image using OpenAI Images Edits API
        /// </summary>
        /// <param name="xiApiKey"></param>
        /// <param name="xApiKey"></param>
        /// <param name="image">
        /// The sequence to send as the multipart 'image' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="imagename"></param>
        /// <param name="inp"></param>
        /// <param name="prompt"></param>
        /// <param name="model"></param>
        /// <param name="responseFormat"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::DeepInfra.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::DeepInfra.OpenAIImagesOut> OpenaiImagesEditsAsync(
            global::System.Buffers.ReadOnlySequence<byte> image,
            string imagename,
            string prompt,
            string model,
            string? xiApiKey = default,
            string? xApiKey = default,
            global::DeepInfra.OpenAIImagesEditsIn? inp = default,
            global::DeepInfra.OpenAIImagesResponseFormat? responseFormat = default,
            global::DeepInfra.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}