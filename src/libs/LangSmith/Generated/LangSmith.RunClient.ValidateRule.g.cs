
#nullable enable

namespace LangSmith
{
    public partial class RunClient
    {

        private static readonly global::LangSmith.AutoSDKServer[] s_ValidateRuleServers = new global::LangSmith.AutoSDKServer[]
        {            new global::LangSmith.AutoSDKServer(
                id: "https-api-smith-langchain-com",
                name: "api.smith.langchain.com",
                url: "https://api.smith.langchain.com/",
                description: ""),
            new global::LangSmith.AutoSDKServer(
                id: "file",
                name: "",
                url: "file:///",
                description: ""),
        };


        private static readonly global::LangSmith.EndPointSecurityRequirement s_ValidateRuleSecurityRequirement0 =
            new global::LangSmith.EndPointSecurityRequirement
            {
                Authorizations = new global::LangSmith.EndPointAuthorizationRequirement[]
                {                    new global::LangSmith.EndPointAuthorizationRequirement
                    {
                        Type = "ApiKey",
                        SchemeId = "ApikeyXApiKey",
                        Location = "Header",
                        Name = "X-API-Key",
                        FriendlyName = "ApiKeyInHeader",
                    },
                },
            };
        private static readonly global::LangSmith.EndPointSecurityRequirement[] s_ValidateRuleSecurityRequirements =
            new global::LangSmith.EndPointSecurityRequirement[]
            {                s_ValidateRuleSecurityRequirement0,
            };
        partial void PrepareValidateRuleArguments(
            global::System.Net.Http.HttpClient httpClient,
            global::LangSmith.RunRulesValidateSchema request);
        partial void PrepareValidateRuleRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::LangSmith.RunRulesValidateSchema request);
        partial void ProcessValidateRuleResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessValidateRuleResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Validate Rule<br/>
        /// Validate a rule by executing it with test data without creating a saved rule.<br/>
        /// This endpoint allows testing LLM-as-judge evaluators before saving them. It accepts<br/>
        /// a rule configuration (same as rule creation) and test data, executes the evaluator,<br/>
        /// and returns the evaluation results in the same format as batch_invoke_evaluator.<br/>
        /// Only LLM-as-judge rules (evaluators) are supported. Code evaluators are not allowed.<br/>
        /// The evaluator execution traces are written to the database (in the "evaluators"<br/>
        /// project), which allows users to see the evaluator execution history.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ValidateRuleAsync(

            global::LangSmith.RunRulesValidateSchema request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await ValidateRuleAsResponseAsync(

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Validate Rule<br/>
        /// Validate a rule by executing it with test data without creating a saved rule.<br/>
        /// This endpoint allows testing LLM-as-judge evaluators before saving them. It accepts<br/>
        /// a rule configuration (same as rule creation) and test data, executes the evaluator,<br/>
        /// and returns the evaluation results in the same format as batch_invoke_evaluator.<br/>
        /// Only LLM-as-judge rules (evaluators) are supported. Code evaluators are not allowed.<br/>
        /// The evaluator execution traces are written to the database (in the "evaluators"<br/>
        /// project), which allows users to see the evaluator execution history.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>> ValidateRuleAsResponseAsync(

            global::LangSmith.RunRulesValidateSchema request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareValidateRuleArguments(
                httpClient: HttpClient,
                request: request);


            var __authorizations = global::LangSmith.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_ValidateRuleSecurityRequirements,
                operationName: "ValidateRuleAsync");

            using var __timeoutCancellationTokenSource = global::LangSmith.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::LangSmith.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::LangSmith.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::LangSmith.PathBuilder(
                                path: "/api/v1/runs/rules/validate",
                                baseUri: ResolveBaseUri(
                                servers: s_ValidateRuleServers,
                                defaultBaseUrl: "https://api.smith.langchain.com/"));
                            var __path = __pathBuilder.ToString();
                __path = global::LangSmith.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::LangSmith.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareValidateRuleRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::LangSmith.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ValidateRule",
                                methodName: "ValidateRuleAsync",
                                pathTemplate: "\"/api/v1/runs/rules/validate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::LangSmith.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::LangSmith.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ValidateRule",
                                methodName: "ValidateRuleAsync",
                                pathTemplate: "\"/api/v1/runs/rules/validate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LangSmith.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::LangSmith.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::LangSmith.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::LangSmith.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ValidateRule",
                                methodName: "ValidateRuleAsync",
                                pathTemplate: "\"/api/v1/runs/rules/validate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::LangSmith.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessValidateRuleResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ValidateRule",
                                methodName: "ValidateRuleAsync",
                                pathTemplate: "\"/api/v1/runs/rules/validate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::LangSmith.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::LangSmith.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "ValidateRule",
                                methodName: "ValidateRuleAsync",
                                pathTemplate: "\"/api/v1/runs/rules/validate\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Validation Error
                            if ((int)__response.StatusCode == 422)
                            {
                                string? __content_422 = null;
                                global::System.Exception? __exception_422 = null;
                                global::LangSmith.HTTPValidationError? __value_422 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::LangSmith.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_422 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_422 = __content_422 is not { Length: > 0 } ? null : global::LangSmith.HTTPValidationError.FromJson(__content_422, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_422 = __ex;
                                }


                                throw global::LangSmith.ApiException<global::LangSmith.HTTPValidationError>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_422 is { Length: > 0 } ? __content_422 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_422,
                                    responseBody: __content_422,
                                    responseObject: __value_422,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessValidateRuleResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = (global::System.Collections.Generic.IList<object>?)global::System.Text.Json.JsonSerializer.Deserialize(__content, typeof(global::System.Collections.Generic.IList<object>), JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::LangSmith.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LangSmith.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::LangSmith.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = (global::System.Collections.Generic.IList<object>?)await global::System.Text.Json.JsonSerializer.DeserializeAsync(__content, typeof(global::System.Collections.Generic.IList<object>), JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::LangSmith.AutoSDKHttpResponse<global::System.Collections.Generic.IList<object>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::LangSmith.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::LangSmith.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Validate Rule<br/>
        /// Validate a rule by executing it with test data without creating a saved rule.<br/>
        /// This endpoint allows testing LLM-as-judge evaluators before saving them. It accepts<br/>
        /// a rule configuration (same as rule creation) and test data, executes the evaluator,<br/>
        /// and returns the evaluation results in the same format as batch_invoke_evaluator.<br/>
        /// Only LLM-as-judge rules (evaluators) are supported. Code evaluators are not allowed.<br/>
        /// The evaluator execution traces are written to the database (in the "evaluators"<br/>
        /// project), which allows users to see the evaluator execution history.
        /// </summary>
        /// <param name="displayName">
        /// Name of the rule.
        /// </param>
        /// <param name="sessionId">
        /// ID of the tracing project whose runs the rule processes. Set exactly one of session_id and dataset_id.
        /// </param>
        /// <param name="isEnabled">
        /// Whether the rule processes new runs. A disabled rule does nothing.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="datasetId">
        /// ID of the dataset whose experiment runs the rule processes. Set exactly one of session_id and dataset_id.
        /// </param>
        /// <param name="samplingRate">
        /// Fraction of matching runs the rule processes, from 0 to 1. 1 processes every matching run; 0 processes none.
        /// </param>
        /// <param name="filter">
        /// Run filter in the LangSmith filter query language, for example eq(is_root, true). Only runs that match are processed. Empty matches every run.
        /// </param>
        /// <param name="traceFilter">
        /// Filter applied to the root run of each run's trace. Only runs whose trace root matches are processed.
        /// </param>
        /// <param name="treeFilter">
        /// Filter applied to the other runs in each run's trace. Only runs whose trace contains a matching run are processed.
        /// </param>
        /// <param name="threadFilter">
        /// Filter applied to threads. Only for rules with group_by set to thread_id or trajectory_id.
        /// </param>
        /// <param name="backfillFrom">
        /// Start time (RFC 3339) of a one-time backfill over runs that already exist. Unset processes only runs that arrive after the rule is created. A backfill starts only when the rule is created.
        /// </param>
        /// <param name="useCorrectionsDataset">
        /// Whether to store human corrections of the evaluator's feedback in a corrections dataset and use them as few-shot examples. Needs an LLM evaluator with a single feedback key.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="numFewShotExamples">
        /// How many examples from the corrections dataset to include in the evaluator prompt. Used with use_corrections_dataset.
        /// </param>
        /// <param name="extendOnly">
        /// Whether the rule upgrades matching traces to extended retention. With no evaluator or other action set, that is all it does.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="isTracingDisabled">
        /// Whether to skip tracing the evaluator's own runs. Set to false to record each evaluation as a trace.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="extendEvaluatorTraceRetention">
        /// Whether traces the evaluator scores upgrade to extended retention. Needs an evaluator; not allowed on dataset rules. On a project rule with an evaluator, omitting it turns it on.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="extendDatasetTraceRetention">
        /// Whether traces the rule adds to a dataset upgrade to extended retention. Unset means false.
        /// </param>
        /// <param name="extendAnnotationQueueTraceRetention">
        /// Whether traces the rule adds to an annotation queue upgrade to extended retention. Unset means true, or false on a transient rule.
        /// </param>
        /// <param name="extendWebhookTraceRetention">
        /// Whether traces the rule sends to a webhook upgrade to extended retention. Unset means false.
        /// </param>
        /// <param name="transient">
        /// Whether the rule is a one-off backfill, deleted once it has processed the runs up to its creation time.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="addToAnnotationQueueId">
        /// ID of an annotation queue to add matching runs to.
        /// </param>
        /// <param name="addToDatasetId">
        /// ID of a dataset to add matching runs to as examples.
        /// </param>
        /// <param name="addToDatasetPreferCorrection">
        /// Whether examples added to add_to_dataset_id use a run's corrected output when it has one. Needs add_to_dataset_id.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="evaluators">
        /// An inline LLM-as-judge evaluator for the rule, as a list of one item with a structured key (prompt, model, schema, variable_mapping). A rule has at most one evaluator across evaluators, code_evaluators and evaluator_id.
        /// </param>
        /// <param name="codeEvaluators">
        /// An inline code evaluator for the rule, as a list of one item with code and language (python or javascript).
        /// </param>
        /// <param name="evaluatorId">
        /// ID of an existing evaluator to attach to the rule, instead of an inline evaluator.
        /// </param>
        /// <param name="alerts">
        /// No longer supported. A non-empty list is rejected.
        /// </param>
        /// <param name="webhooks">
        /// Webhooks to POST matching runs to, each with a url and optional headers.
        /// </param>
        /// <param name="evaluatorVersion">
        /// Version of the evaluator format. Ignored on create, where the server picks the version; on update, unset keeps the stored version.
        /// </param>
        /// <param name="createAlignmentQueue">
        /// Whether to create an annotation queue for aligning the evaluator with human judgments. Needs an LLM evaluator.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeExtendedStats">
        /// Whether to give the evaluator and webhooks per-type token and cost details for each run. Not for thread or trajectory rules.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="groupBy">
        /// Process whole threads (thread_id) or agent trajectories (trajectory_id) instead of each run. Unset processes each run. Ignored on dataset rules.
        /// </param>
        /// <param name="spendLimit">
        /// Model spend cap for the rule's evaluator, with limit_usd and window (weekly).
        /// </param>
        /// <param name="tracerSessionIssueId">
        /// ID of an issue in the project that this rule's evaluator was created for. Records the evaluator on the issue. Needs session_id.
        /// </param>
        /// <param name="testInputs"></param>
        /// <param name="testOutputs"></param>
        /// <param name="testReferenceOutputs"></param>
        /// <param name="testAttachments"></param>
        /// <param name="testThreadId"></param>
        /// <param name="validateProjectCompatibility">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::System.Collections.Generic.IList<object>> ValidateRuleAsync(
            string displayName,
            double samplingRate,
            global::System.Guid? sessionId = default,
            bool? isEnabled = default,
            global::System.Guid? datasetId = default,
            string? filter = default,
            string? traceFilter = default,
            string? treeFilter = default,
            string? threadFilter = default,
            global::System.DateTime? backfillFrom = default,
            bool? useCorrectionsDataset = default,
            int? numFewShotExamples = default,
            bool? extendOnly = default,
            bool? isTracingDisabled = default,
            bool? extendEvaluatorTraceRetention = default,
            bool? extendDatasetTraceRetention = default,
            bool? extendAnnotationQueueTraceRetention = default,
            bool? extendWebhookTraceRetention = default,
            bool? transient = default,
            global::System.Guid? addToAnnotationQueueId = default,
            global::System.Guid? addToDatasetId = default,
            bool? addToDatasetPreferCorrection = default,
            global::System.Collections.Generic.IList<global::LangSmith.EvaluatorTopLevel>? evaluators = default,
            global::System.Collections.Generic.IList<global::LangSmith.CodeEvaluatorTopLevel>? codeEvaluators = default,
            global::System.Guid? evaluatorId = default,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesPagerdutyAlertSchema>? alerts = default,
            global::System.Collections.Generic.IList<global::LangSmith.RunRulesWebhookSchema>? webhooks = default,
            int? evaluatorVersion = default,
            bool? createAlignmentQueue = default,
            bool? includeExtendedStats = default,
            global::LangSmith.RunRulesValidateSchemaGroupBy? groupBy = default,
            global::LangSmith.RunRuleSpendLimitSchemaInput? spendLimit = default,
            global::System.Guid? tracerSessionIssueId = default,
            object? testInputs = default,
            object? testOutputs = default,
            object? testReferenceOutputs = default,
            object? testAttachments = default,
            string? testThreadId = default,
            bool? validateProjectCompatibility = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::LangSmith.RunRulesValidateSchema
            {
                DisplayName = displayName,
                SessionId = sessionId,
                IsEnabled = isEnabled,
                DatasetId = datasetId,
                SamplingRate = samplingRate,
                Filter = filter,
                TraceFilter = traceFilter,
                TreeFilter = treeFilter,
                ThreadFilter = threadFilter,
                BackfillFrom = backfillFrom,
                UseCorrectionsDataset = useCorrectionsDataset,
                NumFewShotExamples = numFewShotExamples,
                ExtendOnly = extendOnly,
                IsTracingDisabled = isTracingDisabled,
                ExtendEvaluatorTraceRetention = extendEvaluatorTraceRetention,
                ExtendDatasetTraceRetention = extendDatasetTraceRetention,
                ExtendAnnotationQueueTraceRetention = extendAnnotationQueueTraceRetention,
                ExtendWebhookTraceRetention = extendWebhookTraceRetention,
                Transient = transient,
                AddToAnnotationQueueId = addToAnnotationQueueId,
                AddToDatasetId = addToDatasetId,
                AddToDatasetPreferCorrection = addToDatasetPreferCorrection,
                Evaluators = evaluators,
                CodeEvaluators = codeEvaluators,
                EvaluatorId = evaluatorId,
                Alerts = alerts,
                Webhooks = webhooks,
                EvaluatorVersion = evaluatorVersion,
                CreateAlignmentQueue = createAlignmentQueue,
                IncludeExtendedStats = includeExtendedStats,
                GroupBy = groupBy,
                SpendLimit = spendLimit,
                TracerSessionIssueId = tracerSessionIssueId,
                TestInputs = testInputs,
                TestOutputs = testOutputs,
                TestReferenceOutputs = testReferenceOutputs,
                TestAttachments = testAttachments,
                TestThreadId = testThreadId,
                ValidateProjectCompatibility = validateProjectCompatibility,
            };

            return await ValidateRuleAsync(
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}