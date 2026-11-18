using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Selenium_POM_2026.RestAPI_Testing_Basics
{
    [AllureNUnit]
    public class ApiKeyCustomHeader
    {
        private string URL = "https://postman-echo.com";

        [Test]
        public async Task APIKeyHeader()
        {
            string apiKey = "my-demo-api-key-12345";
            var client = new RestClient(URL);
            var request = new RestRequest("headers", Method.Get);
            request.AddHeader("x-api-key", apiKey);
            var response = await client.ExecuteAsync<KeyResponse>(request);
            Assert.That(response.Data?.Headers?.ApiKey, Is.EqualTo(apiKey));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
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
}
