
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UrlCitationAnnotation
    {
        /// <summary>
        /// Default Value: url_citation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// One web_search source reference (#3147 design, *Response shape*);<br/>
        /// replayed span offsets validate (extra=ignore) and are dropped.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url_citation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::DeepInfra.UrlCitation UrlCitation { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UrlCitationAnnotation" /> class.
        /// </summary>
        /// <param name="urlCitation">
        /// One web_search source reference (#3147 design, *Response shape*);<br/>
        /// replayed span offsets validate (extra=ignore) and are dropped.
        /// </param>
        /// <param name="type">
        /// Default Value: url_citation
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UrlCitationAnnotation(
            global::DeepInfra.UrlCitation urlCitation,
            string? type)
        {
            this.Type = type;
            this.UrlCitation = urlCitation ?? throw new global::System.ArgumentNullException(nameof(urlCitation));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UrlCitationAnnotation" /> class.
        /// </summary>
        public UrlCitationAnnotation()
        {
        }

    }
}