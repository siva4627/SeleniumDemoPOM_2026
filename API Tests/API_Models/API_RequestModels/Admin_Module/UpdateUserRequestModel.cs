namespace Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.Admin_Module
{
    internal class UpdateUserRequestModel
    {
        public bool ChangePassword { get; set; }
        public int EmpNumber { get; set; }
        public string Password { get; set; } = string.Empty;
        public bool Status { get; set; }
        public int UserRoleId { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
