namespace Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.Admin_Module
{
    internal class CreateUsersResponse
    {
        public User Data { get; set; }
        public List<object> Meta { get; set; }
        public List<object> Rels { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string UserName { get; set; }
        public Employee Employee { get; set; }

        public UserRole UserRole { get; set; }
    }

    public class Employee
    {
        public int EmpNumber { get; set; }
        public string EmployeeId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
    }

    public class UserRole
    {
        public string DisplayName { get; set; }
    }
    public class Meta
    {
        public int Total { get; set; }
    }
    public class UsersResponse
    {
        public List<User> Data { get; set; }
        public Meta Meta { get; set; }
    }
}
