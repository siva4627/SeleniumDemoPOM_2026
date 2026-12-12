using Allure.NUnit;
using NUnit.Framework;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    [TestFixture]
    [NUnit.Framework.Category("API")]
    [AllureNUnit]
    public class EmployeesApi
    {
        private ApiHelperServices apiHelperServices;

        public EmployeesApi()
        {
            apiHelperServices = new ApiHelperServices();
        }

        [Test]
        public async Task GetEmployeeListTest()
        {
            var emp = await apiHelperServices.GetEmployeeList();
            if (emp.Meta.Total > 0)
            {
                Assert.That(emp.Data[0].FirstName, Is.Not.Null);
                Assert.That(emp.Data[0].LastName, Is.Not.Null);
            }
        }

        [Test]
        public async Task GetSpecificEmployee()
        {
            var test = await apiHelperServices.CreateEmployeeForUITest();
            var emp = await apiHelperServices.GetSpecificEmployee(test.Data.EmpNumber);
            Console.WriteLine(emp.Data.FirstName);
            Console.WriteLine(emp.Data.MiddleName);
            Console.WriteLine(emp.Data.LastName);
            Console.WriteLine(emp.Data.EmployeeId);
            //Cleanup
            await apiHelperServices.DeleteEmployee(emp.Data.EmpNumber);

        }

        [Test]
        public async Task CreateEmployeeTest()
        {
            var request = new AddEmployeeRequestModel()
            {
                EmpPicture = null,
                EmployeeId = Guid.NewGuid().ToString("N")[..6],
                FirstName = Guid.NewGuid().ToString("N")[..5],
                LastName = Guid.NewGuid().ToString("N")[..8],
                MiddleName = Guid.NewGuid().ToString("N")[..5]
            };
            var emp = await apiHelperServices.CreateEmployee(request);
            Assert.That(emp.Data.EmployeeId, Is.EqualTo(request.EmployeeId));
            Assert.That(emp.Data.FirstName, Is.EqualTo(request.FirstName));
            Assert.That(emp.Data.LastName, Is.EqualTo(request.LastName));
            //Cleanup
            await apiHelperServices.DeleteEmployee(emp.Data.EmpNumber);
        }

        [Test]
        public async Task UpdateEmployeeTest()
        {
            var request = new UpdateRequestModel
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
            var emp = await apiHelperServices.UpdateEmployee(request);
            Assert.That(emp.Data.Gender.ToString(), Is.EqualTo(request.Gender));
            Assert.That(emp.Data.FirstName, Is.EqualTo(request.FirstName));
            //Cleanup
            await apiHelperServices.DeleteEmployee(emp.Data.EmpNumber);
        }

        [Test]
        public async Task DeleteEmployeeTest()
        {
            var emp = await apiHelperServices.CreateEmployeeForUITest();
            await apiHelperServices.DeleteEmployee(emp.Data.EmpNumber);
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
