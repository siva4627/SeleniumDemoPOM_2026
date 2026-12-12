using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.Admin_Module
{
    internal class EditNationalResponseModel
    {
        [JsonPropertyName("data")]
        public GetNationalitiesResponse Data { get; set; }
    }
}
