using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module
{
    internal class EmployeeResponseModel
    {
        [JsonPropertyName("data")]
        public List<EmployeeDetails> Data { get; set; }
        [JsonPropertyName("meta")]
        public EmpMeta Meta { get; set; }
    }
    public class EmpMeta
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }
    }
    public class EmployeeDetails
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
        [JsonPropertyName("jobTitle")]
        public JobTitle JobTitle { get; set; }
        [JsonPropertyName("empStatus")]
        public EmployeeStatus EmployeeStatus { get; set; }
    }

    public class JobTitle
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }
    }

    public class EmployeeStatus
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
