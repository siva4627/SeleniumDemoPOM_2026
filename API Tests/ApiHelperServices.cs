using NUnit.Framework;
using RestSharp;
using System.Net;

namespace Selenium_POM_2026.API_Tests
{
    internal class ApiHelperServices
    {
        private OrangeHrmApi _orangeHrmApi;
        public ApiHelperServices()
        {
            _orangeHrmApi = new OrangeHrmApi();
        }

        public async Task Initialize()
        {
            await _orangeHrmApi.Login();
        }

        public async Task<CreateUsersResponse> CreateUserForUITest()
        {
            await Initialize();
            int eNumber = await GetUsersLists();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = $"simon_{DateTime.Now:yyyyMMddHHmmss}";
            var body = new CreateUserRequest
            {
                EmpNumber = eNumber,
                Password = "Wolters@123",
                Status = true,
                UserRoleId = 2,
                UserName = name
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task<CreateUsersResponse> CreateUser(CreateUserRequest payload)
        {
            await Initialize();
            //int eNumber = await GetUsersLists();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = $"simon_{DateTime.Now:yyyyMMddHHmmss}";
            //var body = new CreateUserRequest
            //{
            //    EmpNumber = eNumber,
            //    Password = "Wolters@123",
            //    Status = true,
            //    UserRoleId = 2,
            //    UserName = name
            //};
            //var empnumber = payload.Where(x => x.EmpNumber == eNumber);
            request.AddJsonBody(payload);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            //Assert.That(response.Data?.Data!.UserName, Is.EqualTo(name));
            //int id = response.Data.Data.Id;
            //Assert.That(id, Is.Not.Null, "User ID should not be null.");
            return response.Data;
        }

        public async Task<int> GetUsersLists()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var response = await _orangeHrmApi.Client.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            int employeeNumber = 0;
            if (response.IsSuccessful && response?.Data?.Meta?.Total > 0)
            {
                employeeNumber = (int)response.Data?.Data[0].Employee!.EmpNumber!;
            }
            return employeeNumber;
        }

        public async Task<CreateUsersResponse> UpdateUser(int id, int number)
        {
            await Initialize();
            var request = new RestRequest($"web/index.php/api/v2/admin/users/{id}", Method.Put);
            var name = $"UPDATED+{DateTime.Now:yyyyMMddHHmmss}";
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                changePassword = false,
                empNumber = number,
                password = "",
                status = true,
                userRoleId = 2,
                username = name
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Data!.UserName, Is.EqualTo(name));
            return response.Data;
        }

        public async Task DeleteUser(int id)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            var reqBody = new DeleteUsersRequest
            {
                Ids = new[] { id }
            };
            request.AddJsonBody(reqBody);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }
}
