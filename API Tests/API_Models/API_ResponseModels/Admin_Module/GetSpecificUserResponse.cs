namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.Admin_Module
{
    internal class GetSpecificUserResponse
    {
        public UserData Data { get; set; }
        public List<object> Meta { get; set; }
        public List<object> Rels { get; set; }
    }

    public class UserData
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool Deleted { get; set; }
        public bool Status { get; set; }
        public UserEmployee Employee { get; set; }
        public UserRoleInfo UserRole { get; set; }
    }

    public class UserEmployee
    {
        public int EmpNumber { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int? TerminationId { get; set; }
    }

    public class UserRoleInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }
}
