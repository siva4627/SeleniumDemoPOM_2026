using Allure.NUnit;
using NUnit.Framework;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    [AllureNUnit]
    [TestFixture]
    [NUnit.Framework.Category("API")]
    internal class Nationalities
    {
        private OrangeHrmApi _orangeHrmApi;
        private ApiHelperServices apiHelperServices;

        public Nationalities()
        {
            _orangeHrmApi = new OrangeHrmApi();
            apiHelperServices = new ApiHelperServices();
        }

        [Test]
        public async Task GetNationalitiesTest()
        {
            await apiHelperServices.GetNationalities();
        }

        [Test]
        public async Task AddNationalitiesTest()
        {
            string name = Guid.NewGuid().ToString();
            await apiHelperServices.CreateNationality(name);
        }

        [Test]
        public async Task EditNationalitiesTest()
        {
            string name = Guid.NewGuid().ToString();
            await apiHelperServices.EditNationality(name);
        }

        [Test]
        public async Task DeleteNationalitiesTest()
        {
            await apiHelperServices.DeleteNational();
        }
    }

    public class GetNationalitiesResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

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
