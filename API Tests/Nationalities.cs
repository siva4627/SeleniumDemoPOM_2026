using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    [AllureNUnit]
    [TestFixture]
    [NUnit.Framework.Category("API")]
    internal class Nationalities
    {
        private OrangeHrmApi _orangeHrmApi;

        public Nationalities()
        {
            _orangeHrmApi = new OrangeHrmApi();
        }

        [Test]
        public async Task GetNationalities()
        {
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Get);
            request.AddQueryParameter("limit", 50);
            request.AddParameter("offset", 150);
            var response = await _orangeHrmApi.Client.ExecuteAsync<NationalitiesResponseModel>(request);
            Console.WriteLine(response.ErrorMessage);
            var data = response.Data!.Data!;
            Console.WriteLine(response.ErrorMessage);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data[0].Name, Is.Not.Null);
            Assert.That(response.Data?.Meta!.Total, Is.GreaterThan(0));
        }

        [Test]
        public async Task AddNationalities()
        {
            await CreateNational();
        }

        [Test]
        public async Task EditNational()
        {
            int id = await CreateNational();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities/{id}", Method.Put);
            request.AddUrlSegment("id", id);
            var body = new
            {
                Name = Guid.NewGuid().ToString()
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<EditNationalResponseModel>(request);
            var data = response.Data!.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.Name, Is.EqualTo(body.Name));
        }

        public async Task<int> CreateNational()
        {
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Post);
            var body = new
            {
                Name = Guid.NewGuid().ToString(),
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddNationalitiesResponseModel>(request);
            var data = response.Data!.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.Name, Is.EqualTo(body.Name));
            Assert.That(data.Id, Is.GreaterThan(0));
            return (int)data.Id;
        }

        [Test]
        public async Task DeleteNational()
        {
            int id = await CreateNational();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Delete);
            var body = new
            {
                ids = new[] { id }
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var getRequest = new RestRequest("web/index.php/api/v2/admin/nationalities/{id}", Method.Get);
            request.AddUrlSegment("id", id);
            var getResponse = await _orangeHrmApi.Client.ExecuteAsync(getRequest);
            Console.WriteLine(getResponse.StatusCode);
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        }
    }

    public class GetNationalitiesResponse
    {
        [JsonPropertyName("id")]
        public int? Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class MetaNational
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }
    }

    public class NationalitiesResponseModel
    {
        [JsonPropertyName("data")]
        public List<GetNationalitiesResponse> Data { get; set; }

        [JsonPropertyName("meta")]
        public MetaNational Meta { get; set; }
    }

    public class AddNationalitiesResponseModel
    {
        [JsonPropertyName("data")]
        public GetNationalitiesResponse Data { get; set; }
    }

    public class EditNationalResponseModel
    {
        [JsonPropertyName("data")]
        public GetNationalitiesResponse Data { get; set; }
    }
}
