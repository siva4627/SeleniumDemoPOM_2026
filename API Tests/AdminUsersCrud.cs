using Allure.NUnit;
using NUnit.Framework;

namespace Selenium_POM_2026.API_Tests
{
    [AllureNUnit]
    [TestFixture]
    [NUnit.Framework.Category("API")]
    public class AdminUsersCrud
    {
        private ApiHelperServices _apiHelperServices;

        public AdminUsersCrud()
        {
            _apiHelperServices = new ApiHelperServices();
        }

        [Test]
        public async Task GetUsersListsTest()
        {
            var user = await _apiHelperServices.GetUsersLists();
            Assert.That(user.Data[0].Employee.EmpNumber, Is.Not.Null);
        }

        [Test]
        public async Task GetSpecificUserTest()
        {
            var user = await _apiHelperServices.CreateUserForUITest();
            var details = await _apiHelperServices.GetSpecificUser(user.Data.Id);
            Console.WriteLine(details.Data.Employee.FirstName);
            Console.WriteLine(details.Data.UserRole.DisplayName);
            //Cleanup 
            await _apiHelperServices.DeleteUser(user.Data.Id);

        }

        [Test]
        public async Task UserCreationTest()
        {
            var user = await _apiHelperServices.GetUsersLists();
            var name = $"simon_{DateTime.Now:yyyyMMddHHmmss}";
            var request = new CreateUserRequest
            {
                EmpNumber = user.Data[0].Employee.EmpNumber,
                Password = "Wolters@123",
                Status = true,
                UserRoleId = 2,
                UserName = name
            };
            var userResponse = await _apiHelperServices.CreateUser(request);
            Assert.That(userResponse, Is.Not.Null);
            Assert.That(userResponse.Data.UserName, Is.EqualTo(name));
            Assert.That(userResponse.Data.Employee.EmpNumber, Is.EqualTo(request.EmpNumber));
            //Cleanup 
            await _apiHelperServices.DeleteUser(userResponse.Data.Id);
        }

        [Test]
        public async Task UpdateUserDataTest()
        {
            var user = await _apiHelperServices.CreateUserForUITest();
            var request = new UpdateUserRequestModel
            {
                ChangePassword = false,
                EmpNumber = user.Data.Employee.EmpNumber,
                Password = "",
                Status = true,
                UserRoleId = 2,
                Username = Guid.NewGuid().ToString("N")[..5]
            };

            var response = await _apiHelperServices.UpdateUser(user.Data.Id, request);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Data.UserName, Is.Not.EqualTo(user.Data.UserName));
            Assert.That(response.Data.UserName, Is.EqualTo(request.Username));
            Assert.That(response.Data.Employee.EmpNumber, Is.EqualTo(request.EmpNumber));
            //Cleanup 
            await _apiHelperServices.DeleteUser(response.Data.Id);
        }

        [Test]
        public async Task DeleteUserTest()
        {
            var data = await _apiHelperServices.CreateUserForUITest();
            await _apiHelperServices.DeleteUser(data.Data.Id);
        }
    }
    public class DeleteUsersRequest
    {
        public int[] Ids { get; set; }
    }

    public class CreateUserRequest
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

    public class UpdateUserRequestModel
    {
        public bool ChangePassword { get; set; }
        public int EmpNumber { get; set; }
        public string Password { get; set; } = string.Empty;
        public bool Status { get; set; }
        public int UserRoleId { get; set; }
        public string Username { get; set; } = string.Empty;
    }
}
