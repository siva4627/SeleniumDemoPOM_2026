namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module
{
    internal class GetSepcificEmployeeResponse
    {
        public EmployeeData Data { get; set; }
        public List<object> Meta { get; set; }
        public List<object> Rels { get; set; }
    }

    public class EmployeeData
    {
        public int EmpNumber { get; set; }
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public int? TerminationId { get; set; }
    }
}
