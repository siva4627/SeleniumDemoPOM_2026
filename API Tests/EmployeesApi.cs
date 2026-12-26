using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module;
using Selenium_POM_2026.Utilities;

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
            //Cleanup
            await apiHelperServices.DeleteEmployee(emp.Data.EmpNumber);
        }

        [Test]
        public async Task CreateEmployeeTest()
        {
            var request = new AddEmployeeRequestModel()
            {
                EmpPicture = null,
                EmployeeId = TestHelper.GetRandomString(5),
                FirstName = TestHelper.GetRandomString(6),
                LastName = TestHelper.GetRandomString(6),
                MiddleName = TestHelper.GetRandomString(6)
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
                EmployeeId = TestHelper.GetRandomString(8),
                FirstName = TestHelper.GetRandomString(6),
                Gender = "1",
                LastName = TestHelper.GetRandomString(6),
                MiddleName = TestHelper.GetRandomString(6),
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
