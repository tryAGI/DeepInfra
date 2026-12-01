
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TaxIdsOut
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tax_ids")]
        public global::System.Collections.Generic.IList<global::DeepInfra.TaxIdOut>? TaxIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TaxIdsOut" /> class.
        /// </summary>
        /// <param name="taxIds"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TaxIdsOut(
            global::System.Collections.Generic.IList<global::DeepInfra.TaxIdOut>? taxIds)
        {
            this.TaxIds = taxIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TaxIdsOut" /> class.
        /// </summary>
        public TaxIdsOut()
        {
        }

    }
}