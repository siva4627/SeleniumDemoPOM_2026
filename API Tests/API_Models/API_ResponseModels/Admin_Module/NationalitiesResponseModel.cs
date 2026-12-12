using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.Admin_Module
{
    internal class NationalitiesResponseModel
    {
        [JsonPropertyName("data")]
        public List<GetNationalitiesResponse> Data { get; set; }

        [JsonPropertyName("meta")]
        public MetaNational Meta { get; set; }
    }
    public class MetaNational
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }
    }

    public class GetNationalitiesResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
