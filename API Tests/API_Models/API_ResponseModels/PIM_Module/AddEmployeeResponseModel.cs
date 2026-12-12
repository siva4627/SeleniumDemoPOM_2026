using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module
{
    internal class AddEmployeeResponseModel
    {
        [JsonPropertyName("data")]
        public AddEmployeeResponse Data { get; set; }
    }

    internal class AddEmployeeResponse
    {
        [JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
    }
}
