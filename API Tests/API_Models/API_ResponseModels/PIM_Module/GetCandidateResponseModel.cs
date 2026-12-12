using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module
{
    internal class GetCandidateResponseModel
    {
        [JsonPropertyName("data")]
        public List<CandidateListItem> Data { get; set; }

        [JsonPropertyName("meta")]
        public MetaCandidate Meta { get; set; }
    }
    public class MetaCandidate
    {
        [JsonPropertyName("total")]
        public int? Total { get; set; }
    }

    public class CandidateListItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("vacancy")]
        public Vacancy Vacancy { get; set; }
    }

    public class Vacancy
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("hiringManager")]
        public HiringManager HiringManager { get; set; }
    }

    public class HiringManager
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
    }
}
