#nullable enable

namespace LangSmith
{
    public partial interface IDirectoriesClient
    {
        /// <summary>
        /// Get file<br/>
        /// Returns one file of an agent or skill repository as its bytes, at a commit, a tag, or "latest". Files in linked directories are read at the version that commit links to. Text is returned as text/plain; anything else as application/octet-stream. The ETag is the SHA-256 of the bytes.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GetFileAsync(
            string owner,
            string repo,
            string commit,
            string filePath,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get file<br/>
        /// Returns one file of an agent or skill repository as its bytes, at a commit, a tag, or "latest". Files in linked directories are read at the version that commit links to. Text is returned as text/plain; anything else as application/octet-stream. The ETag is the SHA-256 of the bytes.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> GetFileAsStreamAsync(
            string owner,
            string repo,
            string commit,
            string filePath,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get file<br/>
        /// Returns one file of an agent or skill repository as its bytes, at a commit, a tag, or "latest". Files in linked directories are read at the version that commit links to. Text is returned as text/plain; anything else as application/octet-stream. The ETag is the SHA-256 of the bytes.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::System.IO.Stream>> GetFileAsStreamAsResponseAsync(
            string owner,
            string repo,
            string commit,
            string filePath,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get file<br/>
        /// Returns one file of an agent or skill repository as its bytes, at a commit, a tag, or "latest". Files in linked directories are read at the version that commit links to. Text is returned as text/plain; anything else as application/octet-stream. The ETag is the SHA-256 of the bytes.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GetFileWriteToAsync(
            string owner,
            string repo,
            string commit,
            string filePath,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get file<br/>
        /// Returns one file of an agent or skill repository as its bytes, at a commit, a tag, or "latest". Files in linked directories are read at the version that commit links to. Text is returned as text/plain; anything else as application/octet-stream. The ETag is the SHA-256 of the bytes.
        /// </summary>
        /// <param name="owner"></param>
        /// <param name="repo"></param>
        /// <param name="commit"></param>
        /// <param name="filePath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<byte[]>> GetFileAsResponseAsync(
            string owner,
            string repo,
            string commit,
            string filePath,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}