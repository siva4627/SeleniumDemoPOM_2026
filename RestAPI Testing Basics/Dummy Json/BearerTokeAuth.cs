using System;
using RestSharp;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Net;

namespace Selenium_POM_2026.RestAPI_Testing_Basics.Dummy_Json
{
    public class BearerTokeAuth
    {
        private string URL = "https://dummyjson.com";
        private RestClient RestClient;

        public BearerTokeAuth()
        {
            RestClient = new RestClient(URL);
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
            var response = await RestClient.ExecuteAsync<LoginResponseModel>(request);
            var data = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            List<string> Tokes = new List<string>();
            Tokes.Add(data.accessToken);
            Tokes.Add(data.refreshToken);
            return Tokes;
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
            var response = await RestClient.ExecuteAsync<LoginResponseModel>(request);
            var data = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data.email, Is.EqualTo("emily.johnson@x.dummyjson.com"));
            Assert.That(data.firstName, Is.EqualTo("Emily"));
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(response.Content);
        }

        [Test]
        public async Task GetAccessTokenByUsingRefreshToken()
        {
            var tokens = await Login();
            var refreshtoken = tokens[1];
            Console.WriteLine(refreshtoken);
            var request = new RestRequest("auth/refresh", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                refreshToken = refreshtoken,
                expiresInMins = 30
            };
            request.AddBody(body);
            var response = await RestClient.ExecuteAsync<LoginResponseModel>(request);
            var data = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.accessToken, Is.Not.Null);
        }
    }

    public class LoginResponseModel
    {
        public int id { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string gender { get; set; }
        public string image { get; set; }
        public string accessToken { get; set; }
        public string refreshToken { get; set; }
    }
}
