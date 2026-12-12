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
        private ApiHelperServices apiHelperServices;

        public Nationalities()
        {
            apiHelperServices = new ApiHelperServices();
        }

        [Test]
        public async Task GetNationalitiesTest()
        {
            var national = await apiHelperServices.GetNationalities();
            Assert.That(national, Is.Not.Null);
            Assert.That(national.Data[0].Name, Is.Not.Null);
        }

        [Test]
        public async Task AddNationalitiesTest()
        {
            string name = Guid.NewGuid().ToString();
            var national = await apiHelperServices.CreateNationality(name);
            Assert.That(national.Data.Name, Is.EqualTo(name));
            await apiHelperServices.DeleteNational(national.Data.Id);
        }

        [Test]
        public async Task EditNationalitiesTest()
        {
            string name = Guid.NewGuid().ToString();
            var national = await apiHelperServices.EditNationality(name);
            Assert.That(national.Data.Name, Is.EqualTo(name));
            await apiHelperServices.DeleteNational(national.Data.Id);
        }

        [Test]
        public async Task DeleteNationalitiesTest()
        {
            var national = await apiHelperServices.CreateNationalityForUI();
            await apiHelperServices.DeleteNational(national.Data.Id);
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
