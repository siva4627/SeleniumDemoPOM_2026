using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.Admin_Module;
using Selenium_POM_2026.Utilities;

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
            Assert.That(details.Data.Employee.FirstName, Is.Not.Empty);
            Assert.That(details.Data.UserRole.DisplayName, Is.Not.Empty);
            //Cleanup 
            await _apiHelperServices.DeleteUser(user.Data.Id);

        }

        [Test]
        public async Task UserCreationTest()
        {
            var user = await _apiHelperServices.GetUsersLists();
            var name = TestHelper.GetRandomString(6);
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
                Username = TestHelper.GetRandomString(8)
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
}
