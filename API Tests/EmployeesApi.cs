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
        private OrangeHrmApi _organisationHrmApi;

        public EmployeesApi()
        {
            _organisationHrmApi = new OrangeHrmApi();
        }

        [Test]
        public async Task GetEmployee()
        {
            await _organisationHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Get)
                .AddQueryParameter("limit", "50")
                .AddQueryParameter("offset", "0")
                .AddQueryParameter("model", "detailed")
                .AddQueryParameter("includeEmployees", "onlyCurrent")
                .AddQueryParameter("sortField", "employee.firstName")
                .AddQueryParameter("sortOrder", "ASC");
            request.AddHeader("Content-Type", "application/json");

            var response = await _organisationHrmApi.restClient.ExecuteAsync<EmployeeResponseModel>(request);
            var data = response.Data?.data!;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data[1].firstName, Is.Not.Null);
        }

        [Test]
        public async Task CreateEmployee()
        {
            await _organisationHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Post);
            var body = new AddEmployeeRequestModel()
            {
                empPicture = null,
                employeeId = Guid.NewGuid().ToString("N")[..6],
                firstName = Guid.NewGuid().ToString("N")[..5],
                lastName = Guid.NewGuid().ToString("N")[..8],
                middleName = Guid.NewGuid().ToString("N")[..5]
            };
            request.AddHeader("Content-Type", "application/json");
            request.AddBody(body);
            var response = await _organisationHrmApi.restClient.ExecuteAsync<AddEmployeeResponseModel>(request);
            var data = response.Data?.data!;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data.employeeId, Is.EqualTo(body.employeeId));
            Assert.That(data.firstName, Is.EqualTo(body.firstName));
            Assert.That(data.lastName, Is.EqualTo(body.lastName));
        }

        public async Task<int> CreateEmpandGetNum()
        {
            await _organisationHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Post);
            var body = new AddEmployeeRequestModel()
            {
                empPicture = null,
                employeeId = Guid.NewGuid().ToString("N")[..6],
                firstName = Guid.NewGuid().ToString("N")[..6],
                lastName = Guid.NewGuid().ToString("N")[..6],
                middleName = Guid.NewGuid().ToString("N")[..6]
            };
            request.AddHeader("Content-Type", "application/json");
            request.AddBody(body);
            var response = await _organisationHrmApi.restClient.ExecuteAsync<AddEmployeeResponseModel>(request);
            var data = response.Data?.data!;
            return data.empNumber;
        }

        [Test]
        public async Task UpdateEmployee()
        {
            int empNumber = await CreateEmpandGetNum();
            var request = new RestRequest("web/index.php/api/v2/pim/employees/{empNumber}/personal-details", Method.Put);
            request.AddUrlSegment("empNumber", empNumber);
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
            var response = await _organisationHrmApi.restClient.ExecuteAsync<UpdateResponseModel>(request);
            Console.WriteLine(response.Content);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.data!.gender.ToString(), Is.EqualTo(body.Gender));
            Assert.That(response.Data?.data!.firstName, Is.EqualTo(body.FirstName));
        }

        [Test]
        public async Task DeleteEmployee()
        {
            int empNUmber = await CreateEmpandGetNum();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Delete);
            var body = new 
            {
                ids = new[] { empNUmber }
            };
            request.AddBody(body);
            var response = await _organisationHrmApi.restClient.ExecuteAsync(request);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }

    public class AddEmployeeRequestModel
    {
        public string? empPicture {  get; set; }
        public string? employeeId { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? middleName { get; set; }
    }

    public class AddEmployeeResponse
    {
        public int empNumber { get; set; }
        public string? lastName { get; set; }
        public string? firstName { get; set; }
        public string? middleName { get; set; }
        public string? employeeId { get; set; }
    }

    public class AddEmployeeResponseModel
    {
        public AddEmployeeResponse? data { get; set; }
    }

    public class UpdateRequestModel
    {
        [JsonPropertyName("birthday")]
        public string? Birthday { get; set; }

        [JsonPropertyName("drivingLicenseExpiredDate")]
        public DateTime? DrivingLicenseExpiredDate { get; set; }

        [JsonPropertyName("drivingLicenseNo")]
        public string? DrivingLicenseNo { get; set; }

        [JsonPropertyName("employeeId")]
        public string? EmployeeId { get; set; }

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("gender")]
        public string? Gender { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string? MiddleName { get; set; }

        [JsonPropertyName("otherId")]
        public string? OtherId { get; set; }
    }

    public class UpdateEmployee
    {
        public int empNumber { get; set; }
        public string? lastName { get; set; }
        public string? firstName { get; set; }
        public string? middleName { get; set; }
        public string? employeeId { get; set; }
        public int gender { get; set; }
    }

    public class Nationality
    {
        public int id { get; set; }
        public string? name { get; set; }
    }

    public class UpdateResponseModel
    {
        public UpdateEmployee? data { get; set; }
    }

    public class EmployeeDetails
    {
        public int empNumber {  get; set; }
        public string? lastName { get; set; }
        public string? firstName { get; set; }
        public string? middleName { get; set; }
        public string? employeeId { get; set; }
        public JobTitle? jobTitle { get; set; }
        public EmployeeStatus? empStatus { get; set; }
    }

    public class JobTitle
    {
        public string? title { get; set; }
    }

    public class  EmployeeStatus
    {
        public string? name { get; set; }
    }

    public class EmpMeta
    {
        [JsonPropertyName("total")]
        public int total { get; set; }
    }
    public class EmployeeResponseModel
    {
        public List<EmployeeDetails>? data { get; set; } 
        public EmpMeta? Meta { get; set; }
    }

    public class CreateRequestModel
    {
        public int empNUmber { get; set; }
        public string? passowrd { get; set; }
        public string? username { get; set; }
        public bool status { get; set; }
        public int userRoleId { get; set; }
    }

    public class Createemployee
    {
        public int id { get; private set; }
        public string? userName { get; set; }
        public bool status { get; set; }
        public Newdetails? details { get; set; }
        public NewUserRole? UserRole { get; set; }
    }

    public class Newdetails
    {
        public int empNumber { get; set; }
        public string? lastName { get; set; }
        public string? firstName { get; set; }
        public string? middleName { get; set; }
        public string? employeeId { get; set; }
    }

    public class NewUserRole
    {
        public int id { get; set; }
    }

    public class CreateUserResponseModel
    {
        public Createemployee? data {  get; set; }
    }

}
