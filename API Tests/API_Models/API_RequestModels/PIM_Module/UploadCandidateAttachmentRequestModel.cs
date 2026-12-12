using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module
{
    internal class UploadCandidateAttachmentRequestModel
    {
        [JsonPropertyName("attachment")]
        public CandidateAttachmentModel Attachment { get; set; } = new();

        [JsonPropertyName("currentAttachment")]
        public string CurrentAttachment { get; set; } = "replaceCurrent";
    }
    public class CandidateAttachmentModel
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("base64")]
        public string Base64 { get; set; } = string.Empty;
    }
}
