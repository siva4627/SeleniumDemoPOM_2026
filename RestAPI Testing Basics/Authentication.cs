using Allure.NUnit;
using NUnit.Framework;
using OpenQA.Selenium.BiDi.Network;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Net;
using System.Text.Json.Serialization;


namespace Selenium_POM_2026.RestAPI_Testing_Basics
{
    [AllureNUnit]
    public class Authentication
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;
        private const string baseURL = "https://postman-echo.com";

        [Test]
        public async Task BasicAuthentication()
        {
            //Client wide authentication
            var options = new RestClientOptions(baseURL)
            {
                Authenticator = new HttpBasicAuthenticator("postman", "password"),
                
            };
            //var token = "4d16b68107a856bb494afa7c3618.myXPUm3dokZN0sxDINGw171A2WNPfVvrIsAbJeZVKzU.32yFajm2yggIoPQQcaDvr_YGs1I1DRWie6p3ZqsYZg3ff_81HZDUc2D_lQ";
            //request.AddHeader("token", token);
            client = new RestClient(options);
            request = new RestRequest("basic-auth", Method.Get);
            var response = await client.ExecuteAsync<AuthResponse>(request);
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
            client = new RestClient("https://httpbin.org");
            request = new RestRequest("basic-auth/testuser/testpass", Method.Post)
            {
                Authenticator = new HttpBasicAuthenticator("testuser", "testpass")
            };
            response = await client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("\"authenticated\": true"));
            Assert.That(response.Content, Does.Contain("\"user\": \"testuser\""));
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
    }

    public class Headers
    {
        [JsonPropertyName("authorization")]
        public string? Authorization { get; set; }
    }
    public class HeaderResponse
    {
        [JsonPropertyName("headers")]
        public Headers? Headers { get; set; }
    }
    public class AuthResponse
    {
        [JsonPropertyName("authenticated")]
        public bool Authenticated { get; set; }
    }
}
