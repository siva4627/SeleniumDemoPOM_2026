using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using System.Net;

namespace Selenium_POM_2026.RestAPI_Testing_Basics
{
    [AllureNUnit]
    public class AdminUsersCrud
    {
        private OrangeHrmApi _orangeHrmApi;
        private readonly string BaseUrl = "https://opensource-demo.orangehrmlive.com/";

        [Test]
        public async Task GetUsersLists()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", "orangehrm=jcoovrfu4im6tmb9984o6cka24");
            var response = await _orangeHrmApi.restClient.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.Data?.Data[0].Employee.FirstName, Is.Not.Null);
            Assert.That(response.Data?.Data[0].UserRole.DisplayName, Is.EqualTo("Admin"));
            Assert.That(response.Content, Does.Contain("Admin"));
        }


        public async Task<int> CreateUser()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = $"Siva_{DateTime.Now:yyyyMMddHHmmss}";
            var body = new UsersCreation
            {
                username = name,
                password = "Wolters@123",
                status = true,
                userRoleId = 2,
                empNumber = 137
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.restClient.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.Data?.Data.userName, Is.EqualTo(name));
            int id = response.Data.Data.Id;
            Console.WriteLine(id);
            Console.WriteLine(response.Data?.Data.userName);
            return id;
        }

        [Test]
        public async Task UpdateUserDataPartially()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            int id = await CreateUser();
            var request = new RestRequest($"web/index.php/api/v2/admin/users/{id}", Method.Put);
            var name = $"UPDATED+{DateTime.Now:yyyyMMddHHmmss}";
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                changePassword = false,
                empNumber = 137,
                password = "",
                status = true,
                userRoleId = 2,
                username = name
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.restClient.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Data.userName, Is.EqualTo(name));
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
            var reqBody = new DeleteUsersReq
            {
                Ids = new[] { id }
            };
            request.AddJsonBody(reqBody);
            var response = await _orangeHrmApi.restClient.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Console.WriteLine(response.StatusCode);
        }
    }
    public class DeleteUsersReq
    {
        public int[] Ids { get; set; }
    }

    public class UsersCreation
    {
        public int empNumber { get; set; }
        public int userRoleId { get; set; }
        public bool status { get; set; }
        public string username { get; set; }
        public string password { get; set; }
    }
}
