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
        public async Task GetLists()
        {
            await _apiHelperServices.GetUsersLists();
        }

        [Test]
        public async Task UserCreation()
        {
            int eNumber = await _apiHelperServices.GetUsersLists();
            var name = $"simon_{DateTime.Now:yyyyMMddHHmmss}";
            var request = new CreateUserRequest
            {
                EmpNumber = eNumber,
                Password = "Wolters@123",
                Status = true,
                UserRoleId = 2,
                UserName = name
            };
            var userResponse = await _apiHelperServices.CreateUser(request);
            Assert.That(userResponse, Is.Not.Null);
        }

        [Test]
        public async Task UpdateUserDataPartially()
        {
            var user = await _apiHelperServices.CreateUserForUITest();
            var response = await _apiHelperServices.UpdateUser(user.Data.Id, user.Data.Employee.EmpNumber);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.Data.UserName, Is.Not.EqualTo(user.Data.UserName));
        }

        [Test]
        public async Task DeleteUser()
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
}
