using Allure.Net.Commons.Attributes;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.SS.Formula.Functions;
using NUnit.Framework;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Selenium_POM_2026.RestAPI_Testing_Basics.Dummy_Json
{
    public class Products_Api
    {
        private RestClient restClient;
        private string BaseUrl = "https://dummyjson.com";

        [SetUp]
        public void SetUp()
        {
            restClient = new RestClient(BaseUrl);
        }

        [Test]
        public async Task GetAllProducts()
        {
            var request = new RestRequest("/products", Method.Get);
            var response = await restClient.ExecuteAsync<GetAllProductResponse>(request);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.products.Count(), Is.GreaterThan(0));
            Console.WriteLine(response.Data?.Total);
        }

        [Test]
        public async Task GetsingleProduct()
        {
            int productId = 30;
            var request = new RestRequest("/products/{id}", Method.Get);
            request.AddUrlSegment("id", productId);
            var response = await restClient.ExecuteAsync<Product>(request);
            var product = response.Data!;
            Assert.That(response.Content, Is.Not.EqualTo(null));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(product.title, Is.EqualTo("Kiwi"));
            Assert.That(product.id, Is.EqualTo(30));
        }

        [Test]
        public async Task SearchProducts()
        {
            var request = new RestRequest("https://dummyjson.com/products/search?q=phone", Method.Get);
            var response = await restClient.ExecuteAsync<GetAllProductResponse>(request);
            var products = response.Data!.products;
            Assert.That(response.Content, Is.Not.EqualTo(null));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            List<string> categories = new List<string>();
            for (int i = 0; i < response.Data?.Total; i++)
            {
                categories.Add(products[i].category);
            }
            Assert.That(categories, Does.Contain("smartphones"));
        }

        [Test]
        public async Task AddProducts()
        {
            var request = new RestRequest("https://dummyjson.com/products/add", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {
                id = 333,
                title = "siva mohan",
                description = "my rule",
                price = 100,
                brand = "original",
                category = "self made"
            };
            request.AddJsonBody(body);
            var response = await restClient.ExecuteAsync<Product>(request);
            var prodcut = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(prodcut.title, Is.EqualTo("siva mohan"));
            Assert.That(prodcut.brand, Is.EqualTo("original"));
            Console.WriteLine(prodcut.category);
        }

        [Test]
        public async Task UpdateProduct()
        {
            var request = new RestRequest("https://dummyjson.com/products/1", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            var body = new
            {

                title = "siva mohan testing effort put"

            };
            request.AddJsonBody(body);
            var response = await restClient.ExecuteAsync<Product>(request);
            var prodcut = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(prodcut.title, Is.EqualTo("siva mohan testing effort put"));
        }

        [Test]
        public async Task DeleteProduct()
        {
            var request = new RestRequest("https://dummyjson.com/products/1", Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            var response = await restClient.ExecuteAsync<Product>(request);
            var prodcut = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Console.WriteLine(prodcut.isDeleted);
            Console.WriteLine(prodcut.deletedOn);
        }
    }

    public class Product
    {
        public int id { get; set; }
        public string title { get; set; }
        public string category { get; set; }
        public string brand { get; set; }
        public string description { get; set; }
        public Meta meta { get; set; }
        public bool isDeleted { get; set; }
        public string deletedOn { get; set; }

    }

    public class Meta
    {
        public string createdAt { get; set; }
        public string updatedAt { get; set; }
        public string barcode { get; set; }
    }

    public class GetAllProductResponse
    {
        [JsonPropertyName("products")]
        public List<Product>? products { get; set; }
        [JsonPropertyName("total")]
        public int Total { get; set; }
        [JsonPropertyName("skip")]
        public int Skip { get; set; }
        [JsonPropertyName("limit")]
        public int Limit { get; set; }
    }
}



