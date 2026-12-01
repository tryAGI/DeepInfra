
#nullable enable

namespace DeepInfra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeepStartApplicationOut
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("company")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Company { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ceo")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ceo { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("funding")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Funding { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("founded_on")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FoundedOn { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("website")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Website { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nvidia_consent")]
        public bool? NvidiaConsent { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deal")]
        public string? Deal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uid")]
        public string? Uid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        public int? CreatedAt { get; set; }

        /// <summary>
        /// Default Value: pending
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inception_check")]
        public global::DeepInfra.InceptionMemberCheck? InceptionCheck { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejection_reason")]
        public string? RejectionReason { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rejection_note")]
        public string? RejectionNote { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeepStartApplicationOut" /> class.
        /// </summary>
        /// <param name="company"></param>
        /// <param name="ceo"></param>
        /// <param name="funding"></param>
        /// <param name="foundedOn"></param>
        /// <param name="website"></param>
        /// <param name="countryCode"></param>
        /// <param name="nvidiaConsent">
        /// Default Value: false
        /// </param>
        /// <param name="deal"></param>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <param name="createdAt"></param>
        /// <param name="status">
        /// Default Value: pending
        /// </param>
        /// <param name="inceptionCheck"></param>
        /// <param name="rejectionReason"></param>
        /// <param name="rejectionNote"></param>
        /// <param name="email"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeepStartApplicationOut(
            string company,
            string ceo,
            string funding,
            string foundedOn,
            string website,
            string? countryCode,
            bool? nvidiaConsent,
            string? deal,
            string? id,
            string? uid,
            int? createdAt,
            string? status,
            global::DeepInfra.InceptionMemberCheck? inceptionCheck,
            string? rejectionReason,
            string? rejectionNote,
            string? email)
        {
            this.Company = company ?? throw new global::System.ArgumentNullException(nameof(company));
            this.Ceo = ceo ?? throw new global::System.ArgumentNullException(nameof(ceo));
            this.Funding = funding ?? throw new global::System.ArgumentNullException(nameof(funding));
            this.FoundedOn = foundedOn ?? throw new global::System.ArgumentNullException(nameof(foundedOn));
            this.Website = website ?? throw new global::System.ArgumentNullException(nameof(website));
            this.CountryCode = countryCode;
            this.NvidiaConsent = nvidiaConsent;
            this.Deal = deal;
            this.Id = id;
            this.Uid = uid;
            this.CreatedAt = createdAt;
            this.Status = status;
            this.InceptionCheck = inceptionCheck;
            this.RejectionReason = rejectionReason;
            this.RejectionNote = rejectionNote;
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeepStartApplicationOut" /> class.
        /// </summary>
        public DeepStartApplicationOut()
        {
        }

    }
}