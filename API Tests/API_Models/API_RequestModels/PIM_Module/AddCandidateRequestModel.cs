using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module
{
    internal class AddCandidateRequestModel
    {
        [JsonPropertyName("comment")]
        public string Comment { get; set; }

        [JsonPropertyName("consentToKeepData")]
        public bool KeepData { get; set; }

        [JsonPropertyName("contactNumber")]
        public string ContactNumber { get; set; }

        [JsonPropertyName("dateOfApplication")]
        public string DateOfApplication { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("keywords")]
        public string Keywords { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("vacancyId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? VacancyId { get; set; }
    }
}
