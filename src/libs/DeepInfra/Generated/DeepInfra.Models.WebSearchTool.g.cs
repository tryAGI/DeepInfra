
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WebSearchTool
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"web_search"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "web_search";

        /// <summary>
        /// Maximum results returned per search call. Values above 10 are clamped.<br/>
        /// Default Value: 5
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_results")]
        public int? MaxResults { get; set; }

        /// <summary>
        /// Only results from these domains are kept. Entries are bare domains with an optional path prefix; a bare domain covers its subdomains. Wildcards are not supported. Mutually exclusive with exclude_domains.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_domains")]
        public global::System.Collections.Generic.IList<string>? IncludeDomains { get; set; }

        /// <summary>
        /// Results from these domains are dropped. Entries are bare domains with an optional path prefix; a bare domain covers its subdomains. Wildcards are not supported. Mutually exclusive with include_domains.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exclude_domains")]
        public global::System.Collections.Generic.IList<string>? ExcludeDomains { get; set; }

        /// <summary>
        /// Instructions to the model on how to use the search results, e.g. citation style or which sources to prefer. Added to the prompt of every model pass.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("search_prompt")]
        public string? SearchPrompt { get; set; }

        /// <summary>
        /// Search engine serving this request's searches. Omit for the platform default. Engines, tiers and per-search prices: https://deepinfra.com/pricing
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("engine")]
        public string? Engine { get; set; }

        /// <summary>
        /// The engine's search tier, in the provider's own mode names. Omit for the engine's default tier.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tier")]
        public string? Tier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchTool" /> class.
        /// </summary>
        /// <param name="maxResults">
        /// Maximum results returned per search call. Values above 10 are clamped.<br/>
        /// Default Value: 5
        /// </param>
        /// <param name="includeDomains">
        /// Only results from these domains are kept. Entries are bare domains with an optional path prefix; a bare domain covers its subdomains. Wildcards are not supported. Mutually exclusive with exclude_domains.
        /// </param>
        /// <param name="excludeDomains">
        /// Results from these domains are dropped. Entries are bare domains with an optional path prefix; a bare domain covers its subdomains. Wildcards are not supported. Mutually exclusive with include_domains.
        /// </param>
        /// <param name="searchPrompt">
        /// Instructions to the model on how to use the search results, e.g. citation style or which sources to prefer. Added to the prompt of every model pass.
        /// </param>
        /// <param name="engine">
        /// Search engine serving this request's searches. Omit for the platform default. Engines, tiers and per-search prices: https://deepinfra.com/pricing
        /// </param>
        /// <param name="tier">
        /// The engine's search tier, in the provider's own mode names. Omit for the engine's default tier.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebSearchTool(
            int? maxResults,
            global::System.Collections.Generic.IList<string>? includeDomains,
            global::System.Collections.Generic.IList<string>? excludeDomains,
            string? searchPrompt,
            string? engine,
            string? tier,
            string type = "web_search")
        {
            this.Type = type;
            this.MaxResults = maxResults;
            this.IncludeDomains = includeDomains;
            this.ExcludeDomains = excludeDomains;
            this.SearchPrompt = searchPrompt;
            this.Engine = engine;
            this.Tier = tier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebSearchTool" /> class.
        /// </summary>
        public WebSearchTool()
        {
        }

    }
}