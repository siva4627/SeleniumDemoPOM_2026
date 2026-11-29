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
        public RestClient restClient;
        private RestRequest? request;
        private CookieContainer cookieContainer;
        private readonly string BaseURL = "https://opensource-demo.orangehrmlive.com";

        public OrangeHrmApi()
        {
            cookieContainer = new CookieContainer();
            var options = new RestClientOptions(BaseURL)
            {
                FollowRedirects = false,
                CookieContainer = cookieContainer
            };
            restClient = new RestClient(options);
        }

        public async Task<string> GetToken()
        {
            request = new RestRequest("/web/index.php/auth/login", Method.Get);
            var response = await restClient.ExecuteAsync(request);
            var html = response.Content;
            var match = Regex.Match(html!, @":token=""&quot;(.*?)&quot;""");
            string token = string.Empty;

            if (match.Success)
            {
                token = match.Groups[1].Value;
            }

            foreach (Cookie cookie in cookieContainer.GetCookies(new Uri(BaseURL)))
            {
                Console.WriteLine($"{cookie.Name}={cookie.Value}");
            }
            return token;
        }
        public async Task Login()
        {
            var request = new RestRequest("web/index.php/auth/validate", Method.Post);
            var _token = await GetToken();
            request = new RestRequest(
                "/web/index.php/auth/validate",
                Method.Post);

            request.AddStringBody(
                $"_token={_token}&username=Admin&password=admin123",
                DataFormat.None);

            request.AddHeader(
                "Content-Type",
                "application/x-www-form-urlencoded");

            var response = await restClient.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Found));
            Assert.That(response.Content, Is.Not.Null);
        }
        [Test]
        public async Task LoginTest()
        {
            var request = new RestRequest("web/index.php/auth/validate", Method.Post);
            var _token = await GetToken();
            request = new RestRequest(
                "/web/index.php/auth/validate",
                Method.Post);

            request.AddStringBody(
                $"_token={_token}&username=Admin&password=admin123",
                DataFormat.None);

            request.AddHeader(
                "Content-Type",
                "application/x-www-form-urlencoded");

            var response = await restClient.ExecuteAsync(request);
            foreach (Cookie cookie in cookieContainer.GetCookies(
                        new Uri(BaseURL)))
            {
                Console.WriteLine(
                    $"{cookie.Name}={cookie.Value}");
            }
            var content = response.Content;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Found));
            foreach (var header in response.Headers)
            {
                Console.WriteLine($"header Name {header.Name} = {header.Value}");
            }
            //Fetching the list of users
            request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var responsefeth = await restClient.ExecuteAsync<UsersResponse>(request);
            Assert.That(responsefeth.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var firstUser = responsefeth.Data?.Data?.FirstOrDefault();

            Assert.That(firstUser?.Employee?.FirstName ?? string.Empty, Is.Not.Empty);
            Assert.That(firstUser?.UserRole?.DisplayName ?? string.Empty, Is.EqualTo("Admin"));
        }
    }

    public class User
    {
        public int? Id { get; set; }
        public string? userName { get; set; }
        public Employee? Employee { get; set; }

        public UserRole? UserRole { get; set; }
    }

    public class Employee
    {
        public int? EmpNumber { get; set; }
        public string? EmployeeId { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
    }

    public class UserRole
    {
        public string? DisplayName { get; set; }
    }
    public class Meta
    {
        public int? Total { get; set; }
    }
    public class UsersResponse
    {
        public List<User>? Data { get; set; }
        public Meta? Meta { get; set; }
    }

    public class CreateUsersResponse
    {
        public User? Data { get; set; }
        public List<object>? Meta { get; set; }
        public List<object>? Rels { get; set; }
    }

}
