using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using System.Net;

namespace Selenium_POM_2026.API_Tests
{
    [AllureNUnit]
    [TestFixture]
    [NUnit.Framework.Category("API")]
    public class AdminUsersCrud
    {
        private OrangeHrmApi _orangeHrmApi;

        [Test]

        public async Task GetLists()
        {
            await GetUsersLists();
        }

        [Test]
        public async Task UserCreation()
        {
            await CreateUser();
        }

        [Test]
        public async Task UpdateUserDataPartially()
        {
            _orangeHrmApi = new OrangeHrmApi();
            var data = await GetEmployeeIdAndNumber();
            var request = new RestRequest($"web/index.php/api/v2/admin/users/{data.EmpId}", Method.Put);
            var name = $"UPDATED+{DateTime.Now:yyyyMMddHHmmss}";
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                changePassword = false,
                empNumber = data.EmpNumber,
                password = "",
                status = true,
                userRoleId = 2,
                username = name
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Data!.UserName, Is.EqualTo(name));
            Console.WriteLine(response.Content);
            Console.WriteLine(response.StatusCode);
        }

        [Test]
        public async Task DeleteUser()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            int id = await CreateUser();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            var reqBody = new DeleteUsersRequest
            {
                Ids = new[] { id }
            };
            request.AddJsonBody(reqBody);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Console.WriteLine(response.StatusCode);
        }

        public async Task<int> GetUsersLists()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var response = await _orangeHrmApi.Client.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            int employeeNumber = 0;
            if (response.IsSuccessful && response?.Data?.Meta?.Total > 0)
            {
                employeeNumber = (int)response.Data?.Data[0].Employee!.EmpNumber!;
            }
            return employeeNumber;
        }
        public async Task<EmployeeNumberAndId> GetEmployeeIdAndNumber()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            int eNumber = await GetUsersLists();
            int id = await CreateUser();
            var data = new EmployeeNumberAndId
            {
                EmpId = (int)id,
                EmpNumber = eNumber,
            };
            return data;
        }
        public async Task<int> CreateUser()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            int eNumber = await GetUsersLists();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = $"Siva_{DateTime.Now:yyyyMMddHHmmss}";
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
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.Data?.Data!.UserName, Is.EqualTo(name));
            int? id = response?.Data?.Data!.Id;
            Assert.That(id, Is.Not.Null, "User ID should not be null.");
            return id ?? throw new InvalidOperationException("User ID is null.");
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

    public class EmployeeNumberAndId
    {
        public int EmpNumber { get; set; }
        public int EmpId { get; set; }
    }
}
