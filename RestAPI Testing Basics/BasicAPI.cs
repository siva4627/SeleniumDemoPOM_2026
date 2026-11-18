using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using Allure.NUnit;

namespace Selenium_POM_2026.RestAPI_Testing_Basics
{
    [AllureNUnit]
    public class BasicAPI
    {
        private RestClient client;
        private const string BaseUrl = "https://jsonplaceholder.typicode.com";

        [SetUp]
        public void Setup()
        {
            //Initialize 
            //A RestSharp client can be instantiated by one of its constructors. Two most commonly used constructors are:
            //BaseURL and ClientOptions
            var option = new RestClientOptions(BaseUrl)
            {
                //Timeout
                Timeout = TimeSpan.FromSeconds(30)
            }; 
            client = new RestClient(option);
        }

        [Test]
        public async Task VerifyBasicGetData()
        {
            var request = new RestRequest("posts/1", Method.Get);
            request.AddHeader("Accept", "application/json");

            var response = await client.GetAsync(request);
            //Assertions
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.ContentType, Is.EqualTo("application/json"));
            Console.WriteLine("status {0} content {1} Type{2}", response.StatusCode, response.Content, response.ContentType);
            // Advanced: Deserialize response to a C# model
            var post =  await client.GetAsync<Post>("posts/1");
            Assert.That(post, Is.Not.Null);
            Assert.That(post?.Id, Is.EqualTo(1));
        }

        [Test]
        public async Task PostData()
        {
            var request = new RestRequest("posts", Method.Post);

            // Automatically serialize object to JSON body
            var newPost = new Post
            {
                Title = "siva mohan",
                Id = 0003,
                Body = "Let crack this out"
            };

            request.AddJsonBody(newPost);
            // JSONPlaceholder returns 201 Created for POST requests
            var response = await client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Content, Does.Contain("Let crack this out"));
        }

        [Test]
        public async Task UpdateData()
        {
            var request = new RestRequest("posts/1", Method.Put);
            // Automatically serialize object to JSON body
            var updatePost = new Post
            {
                Title = "updated siva mohan",
                Id = 0003,
                Body = "updatedLet crack this out",
                UserId = 1
            };
            request.AddJsonBody(updatePost);
            var response = await client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("updated siva mohan"));
        }

        [Test]
        public async Task DeleteData()
        {
            var request = new RestRequest("posts/1", Method.Delete);
            var response = await client.ExecuteAsync<Post>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [TearDown]
        public void TearDown()
        {
            client.Dispose();
        }
    }

    // Simple Model Class for Serialization/Deserialization
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
