using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module;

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
}
