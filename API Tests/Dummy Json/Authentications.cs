using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests.Dummy_Json
{
    [TestFixture]
    [NUnit.Framework.Category("API")]
    [AllureNUnit]
    internal class Authentications
    {
        private RestClient _client;
        private RestRequest _request;
        private RestResponse _response;
        private const string BaseUrl = "https://postman-echo.com";
        private string _url = "https://postman-echo.com";

        [Test]
        public async Task BasicAuthentication()
        {
            //Client wide authentication
            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new HttpBasicAuthenticator("postman", "password"),

            };
            //request.AddHeader("token", token);
            _client = new RestClient(options);
            _request = new RestRequest("basic-auth", Method.Get);
            var response = await _client.ExecuteAsync<AuthResponse>(_request);
            //Assert
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.IsSuccessful, Is.True);
            Assert.That(response.Content, Is.Not.Null);
            //Data! - Null forgiving operator
            Assert.That(response.Data!.Authenticated, Is.True);
            Console.WriteLine(response.Data.Authenticated.ToString());
        }

        [Test]
        public async Task BasicAuthPerRequest()
        {
            //Per request authetication
            _client = new RestClient("https://httpbin.org");
            _request = new RestRequest("basic-auth/testuser/testpass", Method.Post)
            {
                Authenticator = new HttpBasicAuthenticator("testuser", "testpass")
            };
            _response = await _client.ExecuteAsync(_request);
            Assert.That(_response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(_response.Content, Does.Contain("\"authenticated\": true"));
            Assert.That(_response.Content, Does.Contain("\"user\": \"testuser\""));
        }

        [Test]
        public async Task JwtAuthenticatorTest()
        {
            string url = "https://postman-echo.com";
            string jwtToken =
                "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9." +
            "eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IlRlc3QgVXNlciIsInJvbGUiOiJhZG1pbiJ9." +
            "SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c";

            var options = new RestClientOptions(url)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };
            using var client = new RestClient(options);
            var request = new RestRequest("headers", Method.Get);
            var response = await client.ExecuteAsync<HeaderResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data!.Headers, Is.Not.Null);
            Assert.That(response.Data.Headers!.Authorization, Is.EqualTo($"Bearer {jwtToken}"));
        }
        [Test]
        public async Task ApiKeyHeader()
        {
            string apiKey = "my-demo-api-key-12345";
            var client = new RestClient(_url);
            var request = new RestRequest("headers", Method.Get);
            request.AddHeader("x-api-key", apiKey);
            var response = await client.ExecuteAsync<KeyResponse>(request);
            Assert.That(response.Data?.Headers?.ApiKey, Is.EqualTo(apiKey));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }

    public class Headers
    {
        [JsonPropertyName("authorization")]
        public string Authorization { get; set; }
    }
    public class HeaderResponse
    {
        [JsonPropertyName("headers")]
        public Headers Headers { get; set; }
    }
    public class AuthResponse
    {
        [JsonPropertyName("authenticated")]
        public bool Authenticated { get; set; }
    }

    public class KeyHeaders
    {
        [JsonPropertyName("x-api-key")]
        public string ApiKey { get; set; }
    }
    public class KeyResponse
    {
        [JsonPropertyName("headers")]
        public KeyHeaders Headers { get; set; }
    }
}

