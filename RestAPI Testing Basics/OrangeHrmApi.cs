using Allure.NUnit;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using OpenQA.Selenium.Internal;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Selenium_POM_2026.RestAPI_Testing_Basics
{
    [TestFixture]
    [AllureNUnit]
    public class OrangeHrmApi
    {
        private RestClient restClient;
        private RestRequest request;
        private CookieContainer cookieContainer;
        private RestResponse response;
        private readonly string BaseURL = "https://opensource-demo.orangehrmlive.com";

        [SetUp]
        public void SetUp()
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
            var match = Regex.Match(html, @":token=""&quot;(.*?)&quot;""");
            string token = string.Empty;

            if (match.Success)
            {
                token = match.Groups[1].Value;
                Console.WriteLine($"Token = {token}");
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
            Assert.That(responsefeth.Data?.Data[0].Employee.FirstName, Is.Not.Null);
            Assert.That(responsefeth.Data?.Data[0].UserRole.DisplayName, Is.EqualTo("Admin"));
        }

        [Test]
        public async Task GetUsersList()
        {
            var _token = await GetToken();
            await Login();
            request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", "orangehrm=jcoovrfu4im6tmb9984o6cka24");
            var response = await restClient.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.Data?.Data[0].Employee.FirstName, Is.Not.Null);
            Assert.That(response.Data?.Data[0].UserRole.DisplayName, Is.EqualTo("Admin"));
            Assert.That(response.Content, Does.Contain("Admin"));
        }
    }

    public class User
    {
        public int Id { get; set; }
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

}
