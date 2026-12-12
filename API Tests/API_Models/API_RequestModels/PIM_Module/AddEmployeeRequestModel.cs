using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module
{
    internal class AddEmployeeRequestModel
    {
        [JsonPropertyName("empPicture")]
        public string EmpPicture { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
    }
}
