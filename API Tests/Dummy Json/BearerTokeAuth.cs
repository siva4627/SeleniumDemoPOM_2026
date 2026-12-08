using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using System.Net;

namespace Selenium_POM_2026.API_Tests.Dummy_Json
{
    [TestFixture]
    [NUnit.Framework.Category("API")]
    [AllureNUnit]
    public class BearerTokenAuth
    {
        private string _baseUrl = "https://dummyjson.com";
        private RestClient _restClient;

        public BearerTokenAuth()
        {
            _restClient = new RestClient(_baseUrl);
        }

        public async Task<List<string>> Login()
        {
            var request = new RestRequest("/auth/login", Method.Post);
            var body = new
            {
                username = "emilys",
                password = "emilyspass",
                expiresInMins = 30
            };
            request.AddJsonBody(body);
            var response = await _restClient.ExecuteAsync<LoginResponseModel>(request);
            var data = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            List<string> tokens = new List<string>();
            tokens.Add(data.AccessToken);
            tokens.Add(data.RefreshToken);
            return tokens;
        }

        [Test]
        public async Task GetTokens()
        {
            var tokens = await Login();
            foreach (var token in tokens)
            {
                Console.WriteLine(token);
            }
        }

        [Test]
        public async Task GetCurrentAuthUser()
        {
            var tokens = await Login();
            var request = new RestRequest("auth/me", Method.Get);
            request.AddHeader("Authorization", $"Bearer {tokens[0]}");
            var response = await _restClient.ExecuteAsync<LoginResponseModel>(request);
            var data = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data.Email, Is.EqualTo("emily.johnson@x.dummyjson.com"));
            Assert.That(data.FirstName, Is.EqualTo("Emily"));
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(response.Content);
        }

        [Test]
        public async Task GetAccessTokenByUsingRefreshToken()
        {
            var tokens = await Login();
            var refreshToken = tokens[1];
            Console.WriteLine(refreshToken);
            var request = new RestRequest("auth/refresh", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                refreshToken = refreshToken,
                expiresInMins = 30
            };
            request.AddBody(body);
            var response = await _restClient.ExecuteAsync<LoginResponseModel>(request);
            var data = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.AccessToken, Is.Not.Null);
        }
    }

    public class LoginResponseModel
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string Image { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
