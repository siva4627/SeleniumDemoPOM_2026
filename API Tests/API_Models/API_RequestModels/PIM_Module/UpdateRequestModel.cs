using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module
{
    internal class UpdateRequestModel
    {
        [JsonPropertyName("birthday")]
        public string Birthday { get; set; }

        [JsonPropertyName("drivingLicenseExpiredDate")]
        public DateTime? DrivingLicenseExpiredDate { get; set; }

        [JsonPropertyName("drivingLicenseNo")]
        public string DrivingLicenseNo { get; set; }

        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("gender")]
        public string Gender { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("otherId")]
        public string OtherId { get; set; }
    }
}
