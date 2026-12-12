using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module
{
    internal class EditCandidateResponse
    {
        [JsonPropertyName("data")]
        public AddCandidateResponseData Data { get; set; }
    }
}
