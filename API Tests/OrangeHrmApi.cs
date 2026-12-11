using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.RegularExpressions;

namespace Selenium_POM_2026.API_Tests
{
    [TestFixture]
    [NUnit.Framework.Category("API")]
    [AllureNUnit]
    public class OrangeHrmApi
    {
        public RestClient Client { get; private set; }
        private RestRequest _request;
        private CookieContainer _cookieContainer;
        private readonly string _baseUrl = "https://opensource-demo.orangehrmlive.com";
        //public AdminUsersCrud _adminUsersCrud { get; private set; }

        public OrangeHrmApi()
        {
            _cookieContainer = new CookieContainer();
            var options = new RestClientOptions(_baseUrl)
            {
                FollowRedirects = false,
                CookieContainer = _cookieContainer
            };
            Client = new RestClient(options);
        }

        public async Task<string> GetToken()
        {
            _request = new RestRequest("/web/index.php/auth/login", Method.Get);
            var response = await Client.ExecuteAsync(_request);
            var html = response.Content;
            var match = Regex.Match(html!, @":token=""&quot;(.*?)&quot;""");
            string token = string.Empty;

            if (match.Success)
            {
                token = match.Groups[1].Value;
            }

            foreach (Cookie cookie in _cookieContainer.GetCookies(new Uri(_baseUrl)))
            {
                Console.WriteLine($"{cookie.Name}={cookie.Value}");
            }
            return token;
        }
        public async Task Login()
        {
            var request = new RestRequest("web/index.php/auth/validate", Method.Post);
            var token = await GetToken();
            _request = new RestRequest(
                "/web/index.php/auth/validate",
                Method.Post);

            _request.AddStringBody(
                $"_token={token}&username=Admin&password=admin123",
                DataFormat.None);

            _request.AddHeader(
                "Content-Type",
                "application/x-www-form-urlencoded");

            var response = await Client.ExecuteAsync(_request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Found));
            Assert.That(response.Content, Is.Not.Null);
        }
        [Test]
        public async Task LoginTest()
        {
            var request = new RestRequest("web/index.php/auth/validate", Method.Post);
            var token = await GetToken();
            _request = new RestRequest(
                "/web/index.php/auth/validate",
                Method.Post);

            _request.AddStringBody(
                $"_token={token}&username=Admin&password=admin123",
                DataFormat.None);

            _request.AddHeader(
                "Content-Type",
                "application/x-www-form-urlencoded");

            var response = await Client.ExecuteAsync(_request);
            foreach (Cookie cookie in _cookieContainer.GetCookies(
                        new Uri(_baseUrl)))
            {
                Console.WriteLine(
                    $"{cookie.Name}={cookie.Value}");
            }
            var content = response.Content;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Found));
            if (response.Headers != null)
            {
                foreach (var header in response.Headers)
                {
                    Console.WriteLine($"header Name {header.Name} = {header.Value}");
                }
            }
            //Fetching the list of users
            _request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var responseFetch = await Client.ExecuteAsync<UsersResponse>(_request);
            Assert.That(responseFetch.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var firstUser = responseFetch.Data?.Data?.FirstOrDefault();

            Assert.That(firstUser?.Employee?.FirstName ?? string.Empty, Is.Not.Empty);
            Assert.That(firstUser?.UserRole?.DisplayName ?? string.Empty, Is.EqualTo("Admin"));
        }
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

    public class CreateUsersResponse
    {
        public User Data { get; set; }
        public List<object> Meta { get; set; }
        public List<object> Rels { get; set; }
    }

}
