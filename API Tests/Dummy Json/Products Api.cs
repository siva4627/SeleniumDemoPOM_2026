using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.Admin_Module;
using System.Net;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    [TestFixture]
    [NUnit.Framework.Category("API")]
    [AllureNUnit]
    public class ProductsApi
    {
        private RestClient _restClient;
        private string _baseUrl = "https://dummyjson.com";

        [SetUp]
        public void SetUp()
        {
            _restClient = new RestClient(_baseUrl);
        }

        [Test]
        public async Task GetAllProducts()
        {
            var request = new RestRequest("/products", Method.Get);
            var response = await _restClient!.ExecuteAsync<GetAllProductResponse>(request);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Products!.Count(), Is.GreaterThan(0));
            Console.WriteLine(response.Data?.Total);
        }

        [Test]
        public async Task GetSingleProduct()
        {
            int productId = 30;
            var request = new RestRequest("/products/{id}", Method.Get);
            request.AddUrlSegment("id", productId);
            var response = await _restClient!.ExecuteAsync<Product>(request);
            var product = response.Data!;
            Assert.That(response.Content, Is.Not.EqualTo(null));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(product.Title, Is.EqualTo("Kiwi"));
            Assert.That(product.Id, Is.EqualTo(30));
        }

        [Test]
        public async Task SearchProducts()
        {
            var request = new RestRequest("https://dummyjson.com/products/search?q=phone", Method.Get);
            var response = await _restClient!.ExecuteAsync<GetAllProductResponse>(request);
            var products = response.Data!.Products!;
            Assert.That(response.Content, Is.Not.EqualTo(null));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            List<string> categories = [];
            for (int i = 0; i < response.Data?.Total; i++)
            {
                categories.Add(products[i].Category);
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
            var response = await _restClient!.ExecuteAsync<Product>(request);
            var product = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(product.Title, Is.EqualTo("siva mohan"));
            Assert.That(product.Brand, Is.EqualTo("original"));
            Console.WriteLine(product.Category);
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
            var response = await _restClient!.ExecuteAsync<Product>(request);
            var product = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(product.Title, Is.EqualTo("siva mohan testing effort put"));
        }

        [Test]
        public async Task DeleteProduct()
        {
            var request = new RestRequest("https://dummyjson.com/products/1", Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            var response = await _restClient!.ExecuteAsync<Product>(request);
            var product = response.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Console.WriteLine(product.IsDeleted);
            Console.WriteLine(product.DeletedOn);
        }

        [Test]
        public async Task TestMultipartUploadPetstore()
        {
            var client = new RestClient("https://petstore.swagger.io/v2");
            var request = new RestRequest("pet/{petId}/uploadImage", Method.Post);
            request.AddUrlSegment("petId", 1);

            string filePath = Path.Combine(AppContext.BaseDirectory, "data.txt");
            request.AddFile("file", filePath);
            request.AddParameter("additionalMetadata", "Candidate document test");

            var response = await client.ExecuteAsync(request);
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }

    public class Product
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("title")]
        public string Title { get; set; }
        [JsonPropertyName("category")]
        public string Category { get; set; }
        [JsonPropertyName("brand")]
        public string Brand { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("meta")]
        public Meta Meta { get; set; }
        [JsonPropertyName("isDeleted")]
        public bool IsDeleted { get; set; }
        [JsonPropertyName("deletedOn")]
        public string DeletedOn { get; set; }

    }

    //public class Meta
    //{
    //    [JsonPropertyName("createdAt")]
    //    public string CreatedAt { get; set; }
    //    [JsonPropertyName("updatedAt")]
    //    public string UpdatedAt { get; set; }
    //    [JsonPropertyName("barcode")]
    //    public string Barcode { get; set; }
    //}

    public class GetAllProductResponse
    {
        [JsonPropertyName("products")]
        public List<Product> Products { get; set; }
        [JsonPropertyName("total")]
        public int Total { get; set; }
        [JsonPropertyName("skip")]
        public int Skip { get; set; }
        [JsonPropertyName("limit")]
        public int Limit { get; set; }
    }
}



