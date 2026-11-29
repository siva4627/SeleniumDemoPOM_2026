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
        private OrangeHrmApi? _orangeHrmApi;
        private readonly string BaseUrl = "https://opensource-demo.orangehrmlive.com/";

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
            var data = await GetEmpIDNum();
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
            var response = await _orangeHrmApi.restClient.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Data!.userName, Is.EqualTo(name));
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

        public async Task<int> GetUsersLists()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var response = await _orangeHrmApi.restClient.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            int empNUmber = 0;
            if (response.IsSuccessful && response?.Data?.Meta?.Total > 0)
            {
                empNUmber = (int)response.Data?.Data[0].Employee!.EmpNumber!;
            }
            return empNUmber;
        }
        public async Task<GetEmpNumberandID> GetEmpIDNum()
        {
            _orangeHrmApi = new OrangeHrmApi();
            await _orangeHrmApi.Login();
            int eNumber = await GetUsersLists();
            int id = await CreateUser();
            var data = new GetEmpNumberandID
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
            var body = new UsersCreation
            {
                empNumber = eNumber,
                password = "Wolters@123",
                status = true,
                userRoleId = 2,
                username = name
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.restClient.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.Data?.Data!.userName, Is.EqualTo(name));
            int? id = response?.Data?.Data!.Id;
            return (int)id;
        }
    }
    public class DeleteUsersReq
    {
        public int[]? Ids { get; set; }
    }

    public class UsersCreation
    {
        public int empNumber { get; set; }
        public int userRoleId { get; set; }
        public bool status { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
    }

    public class  GetEmpNumberandID 
    {
        public int EmpNumber { get; set; }
        public int EmpId { get; set; }
    }
}
