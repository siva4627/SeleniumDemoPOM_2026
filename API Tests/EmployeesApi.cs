using Allure.NUnit;
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    [TestFixture]
    [NUnit.Framework.Category("API")]
    [AllureNUnit]
    public class EmployeesApi
    {
        private OrangeHrmApi _orangeHrmApi;

        public EmployeesApi()
        {
            _orangeHrmApi = new OrangeHrmApi();
        }

        [Test]
        public async Task GetEmployee()
        {
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Get)
                .AddQueryParameter("limit", "50")
                .AddQueryParameter("offset", "0")
                .AddQueryParameter("model", "detailed")
                .AddQueryParameter("includeEmployees", "onlyCurrent")
                .AddQueryParameter("sortField", "employee.firstName")
                .AddQueryParameter("sortOrder", "ASC");
            request.AddHeader("Content-Type", "application/json");

            var response = await _orangeHrmApi.Client.ExecuteAsync<EmployeeResponseModel>(request);
            var data = response.Data?.Data!;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data[1].FirstName, Is.Not.Null);
        }

        [Test]
        public async Task CreateEmployee()
        {
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Post);
            var body = new AddEmployeeRequestModel()
            {
                EmpPicture = null,
                EmployeeId = Guid.NewGuid().ToString("N")[..6],
                FirstName = Guid.NewGuid().ToString("N")[..5],
                LastName = Guid.NewGuid().ToString("N")[..8],
                MiddleName = Guid.NewGuid().ToString("N")[..5]
            };
            request.AddHeader("Content-Type", "application/json");
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddEmployeeResponseModel>(request);
            var data = response.Data?.Data!;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data.EmployeeId, Is.EqualTo(body.EmployeeId));
            Assert.That(data.FirstName, Is.EqualTo(body.FirstName));
            Assert.That(data.LastName, Is.EqualTo(body.LastName));
        }

        public async Task<int> CreateEmployeeAndGetNumber()
        {
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Post);
            var body = new AddEmployeeRequestModel()
            {
                EmpPicture = null,
                EmployeeId = Guid.NewGuid().ToString("N")[..6],
                FirstName = Guid.NewGuid().ToString("N")[..6],
                LastName = Guid.NewGuid().ToString("N")[..6],
                MiddleName = Guid.NewGuid().ToString("N")[..6]
            };
            request.AddHeader("Content-Type", "application/json");
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddEmployeeResponseModel>(request);
            var data = response.Data?.Data!;
            return data.EmpNumber;
        }

        [Test]
        public async Task UpdateEmployee()
        {
            int employeeNumber = await CreateEmployeeAndGetNumber();
            var request = new RestRequest("web/index.php/api/v2/pim/employees/{empNumber}/personal-details", Method.Put);
            request.AddUrlSegment("empNumber", employeeNumber);
            var body = new UpdateRequestModel
            {
                Birthday = "1992-02-06",
                DrivingLicenseExpiredDate = null,
                DrivingLicenseNo = "95641236575",
                EmployeeId = new Guid().ToString("N")[..5],
                FirstName = new Guid().ToString("N")[..5],
                Gender = "1",
                LastName = new Guid().ToString("N")[..5],
                MiddleName = new Guid().ToString("N")[..5],
                OtherId = "95365"
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<UpdateResponseModel>(request);
            Console.WriteLine(response.Content);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Data!.Gender.ToString(), Is.EqualTo(body.Gender));
            Assert.That(response.Data?.Data!.FirstName, Is.EqualTo(body.FirstName));
        }

        [Test]
        public async Task DeleteEmployee()
        {
            int employeeNumber = await CreateEmployeeAndGetNumber();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Delete);
            var body = new
            {
                ids = new[] { employeeNumber }
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }

    public class AddEmployeeRequestModel
    {
        [JsonPropertyName("empPicture")]
        public string EmpPicture { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
    }

    public class AddEmployeeResponse
    {
        [JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
    }

    public class AddEmployeeResponseModel
    {
        [JsonPropertyName("data")]
        public AddEmployeeResponse Data { get; set; }
    }

    public class UpdateRequestModel
    {
        [JsonPropertyName("birthday")]
        public string Birthday { get; set; }

        [JsonPropertyName("drivingLicenseExpiredDate")]
        public DateTime? DrivingLicenseExpiredDate { get; set; }

        [JsonPropertyName("drivingLicenseNo")]
        public string DrivingLicenseNo { get; set; }

        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("gender")]
        public string Gender { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("otherId")]
        public string OtherId { get; set; }
    }

    public class UpdateEmployee
    {
        [JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
        [JsonPropertyName("gender")]
        public int Gender { get; set; }
    }

    public class Nationality
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class UpdateResponseModel
    {
        [JsonPropertyName("data")]
        public UpdateEmployee Data { get; set; }
    }

    public class EmployeeDetails
    {
        [JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
        [JsonPropertyName("jobTitle")]
        public JobTitle JobTitle { get; set; }
        [JsonPropertyName("empStatus")]
        public EmployeeStatus EmployeeStatus { get; set; }
    }

    public class JobTitle
    {
        [JsonPropertyName("title")]
        public string Title { get; set; }
    }

    public class EmployeeStatus
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class EmpMeta
    {
        [JsonPropertyName("total")]
        public int Total { get; set; }
    }
    public class EmployeeResponseModel
    {
        [JsonPropertyName("data")]
        public List<EmployeeDetails> Data { get; set; }
        [JsonPropertyName("meta")]
        public EmpMeta Meta { get; set; }
    }

    public class CreateRequestModel
    {
        [JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }
        [JsonPropertyName("password")]
        public string Password { get; set; }
        [JsonPropertyName("username")]
        public string UserName { get; set; }
        [JsonPropertyName("status")]
        public bool Status { get; set; }
        [JsonPropertyName("userRoleId")]
        public int UserRoleId { get; set; }
    }

    public class CreateEmployee
    {
        [JsonPropertyName("id")]
        public int Id { get; private set; }
        [JsonPropertyName("userName")]
        public string UserName { get; set; }
        [JsonPropertyName("status")]
        public bool Status { get; set; }
        [JsonPropertyName("details")]
        public NewDetails Details { get; set; }
        [JsonPropertyName("userRole")]
        public NewUserRole UserRole { get; set; }
    }

    public class NewDetails
    {
        [JsonPropertyName("empNumber")]
        public int EmpNumber { get; set; }
        [JsonPropertyName("lastName")]
        public string LastName { get; set; }
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }
        [JsonPropertyName("employeeId")]
        public string EmployeeId { get; set; }
    }

    public class NewUserRole
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
    }

    public class CreateUserResponseModel
    {
        [JsonPropertyName("data")]
        public CreateEmployee Data { get; set; }
    }

}
