#nullable enable

namespace LangSmith
{
    public partial interface IGatewayPoliciesClient
    {
        /// <summary>
        /// Create a gateway policy<br/>
        /// Creates a gateway policy for the calling organization.<br/>
        /// **policy_type** is one of `spend_cap`, `default_spend_cap`,<br/>
        /// `guard`, `route_config`, `model_fallback`, `rate_limit`, or `default_rate_limit`.<br/>
        /// The shape of `config` depends on policy_type:<br/>
        /// - `spend_cap` / `default_spend_cap`, one limit:<br/>
        /// `{"window": "hourly"|"daily"|"weekly"|"monthly", "limit_usd": &lt;number&gt;}`<br/>
        /// - `spend_cap` / `default_spend_cap`, a limit per window:<br/>
        /// `{"version": 2, "limits": [{"window": "hourly"|"daily"|"weekly"|"monthly", "limit_usd": &lt;number&gt;}]}`<br/>
        /// - `spend_cap` / `default_spend_cap`, a budget for a fixed period:<br/>
        /// `{"version": 2, "limits": [{"window": "custom", "limit_usd": &lt;number&gt;, "start_time": "&lt;RFC 3339&gt;", "end_time": "&lt;RFC 3339&gt;"}]}`<br/>
        /// `start_time` and `end_time` fall on the hour (UTC) and are at most 3 years apart. Custom limits may use<br/>
        /// different periods, e.g. one per semester; each caps spend within its own period. Requests are blocked<br/>
        /// unless at least one of the policy's custom periods is open.<br/>
        /// - `guard`:<br/>
        /// `{"version": 1, "detect": {"pii": &lt;bool&gt;, "secrets": &lt;bool&gt;, "custom": [{"pattern": "&lt;regex&gt;"}]}, "timeout_seconds": &lt;number&gt;, "timeout_action": "allow"|"block"}`<br/>
        /// `timeout_seconds` (optional, 0.1–30) caps guard pipeline execution time; defaults to 2s. `timeout_action` defaults to `allow`.<br/>
        /// `detect.custom` (optional) holds at most one Go regexp (RE2 syntax) of up to 512 bytes; matching text is redacted. Avoid capture groups: if present, only the first group is redacted, wherever that text appears.<br/>
        /// - `route_config`:<br/>
        /// `{"strategy": "priority_fallback", "triggers": {"status_codes": [&lt;int&gt;]}, "fallbacks": [{"model_configs": [{"model_config_id": "&lt;playground-settings-uuid&gt;"}]}]}`<br/>
        /// `triggers` is required, with no default: `status_codes` must be a non-empty list (include 502 and 504 for upstream transport failures). `fallbacks` contains an entry whose `model_configs` are tried in priority order (1–5). `subject_matchers` must be a single `workspace_id` entry.<br/>
        /// - `model_fallback`:<br/>
        /// `{"strategy": "priority_fallback", "triggers": {"status_codes": [429, 502, 503, 504]}, "chain": {"selector": {"type": "provider_model", "provider": "openai", "model": "gpt-4o"}, "candidates": [{"type": "provider_model", "provider": "openai", "model": "gpt-4o-mini"}, {"type": "model_config", "model_config_id": "&lt;playground-settings-uuid&gt;"}]}}`<br/>
        /// Optional `ejection: {"failure_threshold": &lt;1-1000&gt;, "cooldown_seconds": &lt;1-300&gt;}` skips a candidate for `cooldown_seconds` after it fails the chain's triggers `failure_threshold` times within `cooldown_seconds`. Failures are counted per policy and candidate, only provider failures count, and success does not reset the count. The last candidate is never skipped.<br/>
        /// `chain.candidates` is an ordered list of 1–5 direct provider models or saved workspace model configurations. A non-empty `workspace_id` matcher is required. User Group-scoped model fallbacks are not supported. Provider/model selectors are unique within a workspace, while alias names may intentionally shadow a model name.<br/>
        /// With `"strategy": "weighted"`, each request tries the distinct `chain.candidates` in a random order favoring higher `weight` (required, 1–1000), and trigger failures fall through that order. `chain.candidates` must include the selector's model: the same `provider_model`, or for a `providers/&lt;name&gt;` selector, that saved model configuration. An `alias` selector has no such requirement. `priority_fallback` rejects `weight`.<br/>
        /// Optional `"affinity": {"session": true}` on a weighted chain gives each session the same order on every request, seeded from the request's well-known session ID. A new session can draw a different order, and so can editing the chain's candidates or weights. `priority_fallback` rejects `affinity`.<br/>
        /// - `rate_limit` / `default_rate_limit`:<br/>
        /// `{"version": 1, "limits": [{"metric": "requests"|"tokens", "window": "minute"|"hour", "value": &lt;integer&gt;}]}`<br/>
        /// `limits` must be non-empty; each `metric`/`window` pair may appear at most once. `value` is 1..1000000000000000.<br/>
        /// **subject_matchers** is a list of `{key, value}` pairs. Built-in<br/>
        /// keys are `organization_id`, `user_group_id`, `workspace_id`, `agent_uuid`,<br/>
        /// `agent_environment`, `obo_user_id`, `user_id`, `api_key_id`, and `run_rule_id`.<br/>
        /// Values under the same key are ORed; distinct keys are ANDed.<br/>
        /// `user_group_id` must be an organization-level User Group UUID, not a workspace child User Group UUID.<br/>
        /// Membership in a workspace child User Group matches its organization parent User Group ID. User Group IDs are not checked for existence.<br/>
        /// `agent_uuid` and `agent_environment` target requests from Agent<br/>
        /// deployments: `agent_uuid` alone targets those Agents, `agent_environment`<br/>
        /// (`LOCAL`, `DEVELOPMENT`, `STAGING`, or `PRODUCTION`) alone targets<br/>
        /// every Agent in those environments, and both together target those<br/>
        /// Agents in those environments. `agent_uuid` can't be combined with<br/>
        /// `workspace_id`; `agent_environment` alone may add one `workspace_id`.<br/>
        /// An Agent default gives each user an Agent acts on behalf of (OBO) their own limit: one `agent_uuid`,<br/>
        /// `obo_user_id` with an empty value, and optionally one `agent_environment` and one custom<br/>
        /// metadata key with the value requests must send. `obo_user_id` is the user the Agent<br/>
        /// acts on behalf of (OBO). Each child names its user; editing a child makes it that user's<br/>
        /// override. `obo_user_id` is valid only in Agent spend caps and rate limits. A default policy uses an empty built-in matcher value so<br/>
        /// the runtime materializes a child for each subject it sees. A<br/>
        /// `default_spend_cap` and `default_rate_limit` may add one empty custom<br/>
        /// metadata key to bucket each subject by the corresponding<br/>
        /// `X-Gateway-*` request header; the materialized child stores both values.<br/>
        /// With a custom header, the built-in value may name one subject (e.g. one<br/>
        /// `api_key_id`) to bucket only that subject's requests. It replaces the<br/>
        /// organization-wide default of the same kind split by the same header.<br/>
        /// **action** is currently always `block`. Spend caps reject the<br/>
        /// request with 402 when the limit is hit; rate limits reject with<br/>
        /// 429 (with a `Retry-After` hint) when a limit is exceeded; guard<br/>
        /// policies redact matched content in-place before forwarding upstream.<br/>
        /// **Upsert by matchers:** for `spend_cap`, `default_spend_cap`,<br/>
        /// `rate_limit`, `default_rate_limit`, and `guard`, if a policy with<br/>
        /// the same `subject_matchers` already exists in this organization,<br/>
        /// the existing policy is updated in place instead of a duplicate<br/>
        /// being created. `id` is preserved. `route_config` and `model_fallback` do not upsert<br/>
        /// by matchers — name must be unique per organization (409 on<br/>
        /// conflict). Returns 201 either way.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        /// <remarks>
        /// {<br/>
        ///   "name": "monthly-cap",<br/>
        ///   "policy_type": "spend_cap",<br/>
        ///   "action": "block",<br/>
        ///   "subject_matchers": [{"key":"organization_id","value":"&lt;org-uuid&gt;"}],<br/>
        ///   "config": {"window": "monthly", "limit_usd": 100}<br/>
        /// }
        /// </remarks>
        global::System.Threading.Tasks.Task<global::LangSmith.GatewayPoliciesGatewayPolicyRecord> CreateAGatewayPolicyAsync(

            global::LangSmith.GatewayPoliciesCreateGatewayPolicyRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a gateway policy<br/>
        /// Creates a gateway policy for the calling organization.<br/>
        /// **policy_type** is one of `spend_cap`, `default_spend_cap`,<br/>
        /// `guard`, `route_config`, `model_fallback`, `rate_limit`, or `default_rate_limit`.<br/>
        /// The shape of `config` depends on policy_type:<br/>
        /// - `spend_cap` / `default_spend_cap`, one limit:<br/>
        /// `{"window": "hourly"|"daily"|"weekly"|"monthly", "limit_usd": &lt;number&gt;}`<br/>
        /// - `spend_cap` / `default_spend_cap`, a limit per window:<br/>
        /// `{"version": 2, "limits": [{"window": "hourly"|"daily"|"weekly"|"monthly", "limit_usd": &lt;number&gt;}]}`<br/>
        /// - `spend_cap` / `default_spend_cap`, a budget for a fixed period:<br/>
        /// `{"version": 2, "limits": [{"window": "custom", "limit_usd": &lt;number&gt;, "start_time": "&lt;RFC 3339&gt;", "end_time": "&lt;RFC 3339&gt;"}]}`<br/>
        /// `start_time` and `end_time` fall on the hour (UTC) and are at most 3 years apart. Custom limits may use<br/>
        /// different periods, e.g. one per semester; each caps spend within its own period. Requests are blocked<br/>
        /// unless at least one of the policy's custom periods is open.<br/>
        /// - `guard`:<br/>
        /// `{"version": 1, "detect": {"pii": &lt;bool&gt;, "secrets": &lt;bool&gt;, "custom": [{"pattern": "&lt;regex&gt;"}]}, "timeout_seconds": &lt;number&gt;, "timeout_action": "allow"|"block"}`<br/>
        /// `timeout_seconds` (optional, 0.1–30) caps guard pipeline execution time; defaults to 2s. `timeout_action` defaults to `allow`.<br/>
        /// `detect.custom` (optional) holds at most one Go regexp (RE2 syntax) of up to 512 bytes; matching text is redacted. Avoid capture groups: if present, only the first group is redacted, wherever that text appears.<br/>
        /// - `route_config`:<br/>
        /// `{"strategy": "priority_fallback", "triggers": {"status_codes": [&lt;int&gt;]}, "fallbacks": [{"model_configs": [{"model_config_id": "&lt;playground-settings-uuid&gt;"}]}]}`<br/>
        /// `triggers` is required, with no default: `status_codes` must be a non-empty list (include 502 and 504 for upstream transport failures). `fallbacks` contains an entry whose `model_configs` are tried in priority order (1–5). `subject_matchers` must be a single `workspace_id` entry.<br/>
        /// - `model_fallback`:<br/>
        /// `{"strategy": "priority_fallback", "triggers": {"status_codes": [429, 502, 503, 504]}, "chain": {"selector": {"type": "provider_model", "provider": "openai", "model": "gpt-4o"}, "candidates": [{"type": "provider_model", "provider": "openai", "model": "gpt-4o-mini"}, {"type": "model_config", "model_config_id": "&lt;playground-settings-uuid&gt;"}]}}`<br/>
        /// Optional `ejection: {"failure_threshold": &lt;1-1000&gt;, "cooldown_seconds": &lt;1-300&gt;}` skips a candidate for `cooldown_seconds` after it fails the chain's triggers `failure_threshold` times within `cooldown_seconds`. Failures are counted per policy and candidate, only provider failures count, and success does not reset the count. The last candidate is never skipped.<br/>
        /// `chain.candidates` is an ordered list of 1–5 direct provider models or saved workspace model configurations. A non-empty `workspace_id` matcher is required. User Group-scoped model fallbacks are not supported. Provider/model selectors are unique within a workspace, while alias names may intentionally shadow a model name.<br/>
        /// With `"strategy": "weighted"`, each request tries the distinct `chain.candidates` in a random order favoring higher `weight` (required, 1–1000), and trigger failures fall through that order. `chain.candidates` must include the selector's model: the same `provider_model`, or for a `providers/&lt;name&gt;` selector, that saved model configuration. An `alias` selector has no such requirement. `priority_fallback` rejects `weight`.<br/>
        /// Optional `"affinity": {"session": true}` on a weighted chain gives each session the same order on every request, seeded from the request's well-known session ID. A new session can draw a different order, and so can editing the chain's candidates or weights. `priority_fallback` rejects `affinity`.<br/>
        /// - `rate_limit` / `default_rate_limit`:<br/>
        /// `{"version": 1, "limits": [{"metric": "requests"|"tokens", "window": "minute"|"hour", "value": &lt;integer&gt;}]}`<br/>
        /// `limits` must be non-empty; each `metric`/`window` pair may appear at most once. `value` is 1..1000000000000000.<br/>
        /// **subject_matchers** is a list of `{key, value}` pairs. Built-in<br/>
        /// keys are `organization_id`, `user_group_id`, `workspace_id`, `agent_uuid`,<br/>
        /// `agent_environment`, `obo_user_id`, `user_id`, `api_key_id`, and `run_rule_id`.<br/>
        /// Values under the same key are ORed; distinct keys are ANDed.<br/>
        /// `user_group_id` must be an organization-level User Group UUID, not a workspace child User Group UUID.<br/>
        /// Membership in a workspace child User Group matches its organization parent User Group ID. User Group IDs are not checked for existence.<br/>
        /// `agent_uuid` and `agent_environment` target requests from Agent<br/>
        /// deployments: `agent_uuid` alone targets those Agents, `agent_environment`<br/>
        /// (`LOCAL`, `DEVELOPMENT`, `STAGING`, or `PRODUCTION`) alone targets<br/>
        /// every Agent in those environments, and both together target those<br/>
        /// Agents in those environments. `agent_uuid` can't be combined with<br/>
        /// `workspace_id`; `agent_environment` alone may add one `workspace_id`.<br/>
        /// An Agent default gives each user an Agent acts on behalf of (OBO) their own limit: one `agent_uuid`,<br/>
        /// `obo_user_id` with an empty value, and optionally one `agent_environment` and one custom<br/>
        /// metadata key with the value requests must send. `obo_user_id` is the user the Agent<br/>
        /// acts on behalf of (OBO). Each child names its user; editing a child makes it that user's<br/>
        /// override. `obo_user_id` is valid only in Agent spend caps and rate limits. A default policy uses an empty built-in matcher value so<br/>
        /// the runtime materializes a child for each subject it sees. A<br/>
        /// `default_spend_cap` and `default_rate_limit` may add one empty custom<br/>
        /// metadata key to bucket each subject by the corresponding<br/>
        /// `X-Gateway-*` request header; the materialized child stores both values.<br/>
        /// With a custom header, the built-in value may name one subject (e.g. one<br/>
        /// `api_key_id`) to bucket only that subject's requests. It replaces the<br/>
        /// organization-wide default of the same kind split by the same header.<br/>
        /// **action** is currently always `block`. Spend caps reject the<br/>
        /// request with 402 when the limit is hit; rate limits reject with<br/>
        /// 429 (with a `Retry-After` hint) when a limit is exceeded; guard<br/>
        /// policies redact matched content in-place before forwarding upstream.<br/>
        /// **Upsert by matchers:** for `spend_cap`, `default_spend_cap`,<br/>
        /// `rate_limit`, `default_rate_limit`, and `guard`, if a policy with<br/>
        /// the same `subject_matchers` already exists in this organization,<br/>
        /// the existing policy is updated in place instead of a duplicate<br/>
        /// being created. `id` is preserved. `route_config` and `model_fallback` do not upsert<br/>
        /// by matchers — name must be unique per organization (409 on<br/>
        /// conflict). Returns 201 either way.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::LangSmith.ApiException"></exception>
        /// <remarks>
        /// {<br/>
        ///   "name": "monthly-cap",<br/>
        ///   "policy_type": "spend_cap",<br/>
        ///   "action": "block",<br/>
        ///   "subject_matchers": [{"key":"organization_id","value":"&lt;org-uuid&gt;"}],<br/>
        ///   "config": {"window": "monthly", "limit_usd": 100}<br/>
        /// }
        /// </remarks>
        global::System.Threading.Tasks.Task<global::LangSmith.AutoSDKHttpResponse<global::LangSmith.GatewayPoliciesGatewayPolicyRecord>> CreateAGatewayPolicyAsResponseAsync(

            global::LangSmith.GatewayPoliciesCreateGatewayPolicyRequest request,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a gateway policy<br/>
        /// Creates a gateway policy for the calling organization.<br/>
        /// **policy_type** is one of `spend_cap`, `default_spend_cap`,<br/>
        /// `guard`, `route_config`, `model_fallback`, `rate_limit`, or `default_rate_limit`.<br/>
        /// The shape of `config` depends on policy_type:<br/>
        /// - `spend_cap` / `default_spend_cap`, one limit:<br/>
        /// `{"window": "hourly"|"daily"|"weekly"|"monthly", "limit_usd": &lt;number&gt;}`<br/>
        /// - `spend_cap` / `default_spend_cap`, a limit per window:<br/>
        /// `{"version": 2, "limits": [{"window": "hourly"|"daily"|"weekly"|"monthly", "limit_usd": &lt;number&gt;}]}`<br/>
        /// - `spend_cap` / `default_spend_cap`, a budget for a fixed period:<br/>
        /// `{"version": 2, "limits": [{"window": "custom", "limit_usd": &lt;number&gt;, "start_time": "&lt;RFC 3339&gt;", "end_time": "&lt;RFC 3339&gt;"}]}`<br/>
        /// `start_time` and `end_time` fall on the hour (UTC) and are at most 3 years apart. Custom limits may use<br/>
        /// different periods, e.g. one per semester; each caps spend within its own period. Requests are blocked<br/>
        /// unless at least one of the policy's custom periods is open.<br/>
        /// - `guard`:<br/>
        /// `{"version": 1, "detect": {"pii": &lt;bool&gt;, "secrets": &lt;bool&gt;, "custom": [{"pattern": "&lt;regex&gt;"}]}, "timeout_seconds": &lt;number&gt;, "timeout_action": "allow"|"block"}`<br/>
        /// `timeout_seconds` (optional, 0.1–30) caps guard pipeline execution time; defaults to 2s. `timeout_action` defaults to `allow`.<br/>
        /// `detect.custom` (optional) holds at most one Go regexp (RE2 syntax) of up to 512 bytes; matching text is redacted. Avoid capture groups: if present, only the first group is redacted, wherever that text appears.<br/>
        /// - `route_config`:<br/>
        /// `{"strategy": "priority_fallback", "triggers": {"status_codes": [&lt;int&gt;]}, "fallbacks": [{"model_configs": [{"model_config_id": "&lt;playground-settings-uuid&gt;"}]}]}`<br/>
        /// `triggers` is required, with no default: `status_codes` must be a non-empty list (include 502 and 504 for upstream transport failures). `fallbacks` contains an entry whose `model_configs` are tried in priority order (1–5). `subject_matchers` must be a single `workspace_id` entry.<br/>
        /// - `model_fallback`:<br/>
        /// `{"strategy": "priority_fallback", "triggers": {"status_codes": [429, 502, 503, 504]}, "chain": {"selector": {"type": "provider_model", "provider": "openai", "model": "gpt-4o"}, "candidates": [{"type": "provider_model", "provider": "openai", "model": "gpt-4o-mini"}, {"type": "model_config", "model_config_id": "&lt;playground-settings-uuid&gt;"}]}}`<br/>
        /// Optional `ejection: {"failure_threshold": &lt;1-1000&gt;, "cooldown_seconds": &lt;1-300&gt;}` skips a candidate for `cooldown_seconds` after it fails the chain's triggers `failure_threshold` times within `cooldown_seconds`. Failures are counted per policy and candidate, only provider failures count, and success does not reset the count. The last candidate is never skipped.<br/>
        /// `chain.candidates` is an ordered list of 1–5 direct provider models or saved workspace model configurations. A non-empty `workspace_id` matcher is required. User Group-scoped model fallbacks are not supported. Provider/model selectors are unique within a workspace, while alias names may intentionally shadow a model name.<br/>
        /// With `"strategy": "weighted"`, each request tries the distinct `chain.candidates` in a random order favoring higher `weight` (required, 1–1000), and trigger failures fall through that order. `chain.candidates` must include the selector's model: the same `provider_model`, or for a `providers/&lt;name&gt;` selector, that saved model configuration. An `alias` selector has no such requirement. `priority_fallback` rejects `weight`.<br/>
        /// Optional `"affinity": {"session": true}` on a weighted chain gives each session the same order on every request, seeded from the request's well-known session ID. A new session can draw a different order, and so can editing the chain's candidates or weights. `priority_fallback` rejects `affinity`.<br/>
        /// - `rate_limit` / `default_rate_limit`:<br/>
        /// `{"version": 1, "limits": [{"metric": "requests"|"tokens", "window": "minute"|"hour", "value": &lt;integer&gt;}]}`<br/>
        /// `limits` must be non-empty; each `metric`/`window` pair may appear at most once. `value` is 1..1000000000000000.<br/>
        /// **subject_matchers** is a list of `{key, value}` pairs. Built-in<br/>
        /// keys are `organization_id`, `user_group_id`, `workspace_id`, `agent_uuid`,<br/>
        /// `agent_environment`, `obo_user_id`, `user_id`, `api_key_id`, and `run_rule_id`.<br/>
        /// Values under the same key are ORed; distinct keys are ANDed.<br/>
        /// `user_group_id` must be an organization-level User Group UUID, not a workspace child User Group UUID.<br/>
        /// Membership in a workspace child User Group matches its organization parent User Group ID. User Group IDs are not checked for existence.<br/>
        /// `agent_uuid` and `agent_environment` target requests from Agent<br/>
        /// deployments: `agent_uuid` alone targets those Agents, `agent_environment`<br/>
        /// (`LOCAL`, `DEVELOPMENT`, `STAGING`, or `PRODUCTION`) alone targets<br/>
        /// every Agent in those environments, and both together target those<br/>
        /// Agents in those environments. `agent_uuid` can't be combined with<br/>
        /// `workspace_id`; `agent_environment` alone may add one `workspace_id`.<br/>
        /// An Agent default gives each user an Agent acts on behalf of (OBO) their own limit: one `agent_uuid`,<br/>
        /// `obo_user_id` with an empty value, and optionally one `agent_environment` and one custom<br/>
        /// metadata key with the value requests must send. `obo_user_id` is the user the Agent<br/>
        /// acts on behalf of (OBO). Each child names its user; editing a child makes it that user's<br/>
        /// override. `obo_user_id` is valid only in Agent spend caps and rate limits. A default policy uses an empty built-in matcher value so<br/>
        /// the runtime materializes a child for each subject it sees. A<br/>
        /// `default_spend_cap` and `default_rate_limit` may add one empty custom<br/>
        /// metadata key to bucket each subject by the corresponding<br/>
        /// `X-Gateway-*` request header; the materialized child stores both values.<br/>
        /// With a custom header, the built-in value may name one subject (e.g. one<br/>
        /// `api_key_id`) to bucket only that subject's requests. It replaces the<br/>
        /// organization-wide default of the same kind split by the same header.<br/>
        /// **action** is currently always `block`. Spend caps reject the<br/>
        /// request with 402 when the limit is hit; rate limits reject with<br/>
        /// 429 (with a `Retry-After` hint) when a limit is exceeded; guard<br/>
        /// policies redact matched content in-place before forwarding upstream.<br/>
        /// **Upsert by matchers:** for `spend_cap`, `default_spend_cap`,<br/>
        /// `rate_limit`, `default_rate_limit`, and `guard`, if a policy with<br/>
        /// the same `subject_matchers` already exists in this organization,<br/>
        /// the existing policy is updated in place instead of a duplicate<br/>
        /// being created. `id` is preserved. `route_config` and `model_fallback` do not upsert<br/>
        /// by matchers — name must be unique per organization (409 on<br/>
        /// conflict). Returns 201 either way.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="config"></param>
        /// <param name="description"></param>
        /// <param name="enabled"></param>
        /// <param name="name"></param>
        /// <param name="policyType"></param>
        /// <param name="priority"></param>
        /// <param name="subjectMatchers"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::LangSmith.GatewayPoliciesGatewayPolicyRecord> CreateAGatewayPolicyAsync(
            string? action = default,
            object? config = default,
            string? description = default,
            bool? enabled = default,
            string? name = default,
            string? policyType = default,
            int? priority = default,
            global::System.Collections.Generic.IList<global::LangSmith.GatewayPoliciesSubjectMatcher>? subjectMatchers = default,
            global::LangSmith.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}