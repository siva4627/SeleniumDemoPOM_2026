namespace Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.Admin_Module
{
    internal class CreateUserRequest
    {
        [System.Text.Json.Serialization.JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("userRoleId")]
        public int UserRoleId { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public bool Status { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("username")]
        public string UserName { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
