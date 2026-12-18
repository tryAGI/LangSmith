#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace LangSmith
{
    public partial interface IAuditLogsClient
    {
        /// <summary>
        /// Get Audit Logs<br/>
        /// Retrieve audit log records for the authenticated user's organization in OCSF format.<br/>
        /// Requires both start_time and end_time parameters to filter logs within a date range.<br/>
        /// Returns the newest logs first. A page carries next_cursor, which is the value to send<br/>
        /// back as cursor for the next page, and null once the last page has been read.<br/>
        /// Returns results in OCSF API Activity (Class UID: 6003) format,<br/>
        /// which is compatible with security monitoring and SIEM tools.<br/>
        /// Reference: https://schema.ocsf.io/1.7.0/classes/api_activity
        /// </summary>
        /// <param name="pageSize">
        /// Number of audit logs per page, 1 to 100. When omitted, limit is used, which defaults to 10.
        /// </param>
        /// <param name="limit">
        /// Number of audit logs per page when page_size is omitted. Replaced by page_size.<br/>
        /// Default Value: 10
        /// </param>
        /// <param name="cursor">
        /// The next_cursor value from the previous page.
        /// </param>
        /// <param name="workspaceId">
        /// Filter by workspace ID
        /// </param>
        /// <param name="startTime">
        /// Start datetime (inclusive) in ISO 8601 format
        /// </param>
        /// <param name="endTime">
        /// End datetime (inclusive) in ISO 8601 format
        /// </param>
        /// <param name="operations">
        /// Filter by operation names. If omitted, all operations are returned.
        /// </param>
        /// <param name="actorLsUserIds">
        /// Filter by human actor (ls_user_id).
        /// </param>
        /// <param name="actorApiKeyIds">
        /// Filter by API key actor (api_key_id).
        /// </param>
        /// <param name="resourceIds">
        /// Filter by resource ID. Matches if any resource ID is present on the log.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.ListAuditLogsOCSFResponse> GetAuditLogsAsync(
            global::System.DateTime startTime,
            global::System.DateTime endTime,
            int? pageSize = default,
            int? limit = default,
            string? cursor = default,
            global::System.Guid? workspaceId = default,
            global::System.Collections.Generic.IList<global::LangSmith.AuditLogOperation>? operations = default,
            global::System.Collections.Generic.IList<global::System.Guid>? actorLsUserIds = default,
            global::System.Collections.Generic.IList<global::System.Guid>? actorApiKeyIds = default,
            global::System.Collections.Generic.IList<string>? resourceIds = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Audit Logs<br/>
        /// Retrieve audit log records for the authenticated user's organization in OCSF format.<br/>
        /// Requires both start_time and end_time parameters to filter logs within a date range.<br/>
        /// Returns the newest logs first. A page carries next_cursor, which is the value to send<br/>
        /// back as cursor for the next page, and null once the last page has been read.<br/>
        /// Returns results in OCSF API Activity (Class UID: 6003) format,<br/>
        /// which is compatible with security monitoring and SIEM tools.<br/>
        /// Reference: https://schema.ocsf.io/1.7.0/classes/api_activity
        /// </summary>
        /// <param name="pageSize">
        /// Number of audit logs per page, 1 to 100. When omitted, limit is used, which defaults to 10.
        /// </param>
        /// <param name="limit">
        /// Number of audit logs per page when page_size is omitted. Replaced by page_size.<br/>
        /// Default Value: 10
        /// </param>
        /// <param name="cursor">
        /// The next_cursor value from the previous page.
        /// </param>
        /// <param name="workspaceId">
        /// Filter by workspace ID
        /// </param>
        /// <param name="startTime">
        /// Start datetime (inclusive) in ISO 8601 format
        /// </param>
        /// <param name="endTime">
        /// End datetime (inclusive) in ISO 8601 format
        /// </param>
        /// <param name="operations">
        /// Filter by operation names. If omitted, all operations are returned.
        /// </param>
        /// <param name="actorLsUserIds">
        /// Filter by human actor (ls_user_id).
        /// </param>
        /// <param name="actorApiKeyIds">
        /// Filter by API key actor (api_key_id).
        /// </param>
        /// <param name="resourceIds">
        /// Filter by resource ID. Matches if any resource ID is present on the log.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.ListAuditLogsOCSFResponse>> GetAuditLogsAsResponseAsync(
            global::System.DateTime startTime,
            global::System.DateTime endTime,
            int? pageSize = default,
            int? limit = default,
            string? cursor = default,
            global::System.Guid? workspaceId = default,
            global::System.Collections.Generic.IList<global::LangSmith.AuditLogOperation>? operations = default,
            global::System.Collections.Generic.IList<global::System.Guid>? actorLsUserIds = default,
            global::System.Collections.Generic.IList<global::System.Guid>? actorApiKeyIds = default,
            global::System.Collections.Generic.IList<string>? resourceIds = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}