using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module
{
    internal class FileUploadResponse
    {
        [JsonPropertyName("data")]
        public CandidateAttachmentData Data { get; set; }
    }
    public class CandidateAttachmentData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("candidateId")]
        public int CandidateId { get; set; }

        [JsonPropertyName("attachment")]
        public Attachment Attachment { get; set; }
    }
    public class Attachment
    {
        [JsonPropertyName("fileName")]
        public string FileName { get; set; }

        [JsonPropertyName("fileType")]
        public string FileType { get; set; }

        [JsonPropertyName("fileSize")]
        public string FileSize { get; set; }
    }
}
