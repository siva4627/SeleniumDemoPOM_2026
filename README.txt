-------------------------------Nunit----------------------------------------------------------------------------------------------
[TestFixture]
[TestFixture("Chrome")]  //parameterized test fixture 
[SetUp]  //Runs before every test method.
[TearDown] //Runs after every test method.
[OneTimeSetUp]	//Runs only once before all tests in the fixture.
[OneTimeTearDown]	//[OneTimeTearDown]

[Test]	//Marks a method as a test case.
[Test(Description = "Verify valid login")]
[Author("Siva")]
[Category("Smoke")]
[Order(int)]     //Controls execution order.
[Ignore("Reason")] //Skips test execution.

[TestCase] - Pass parameters directly in the attribute.
Examples: [TestCase("admin", "admin123")]
[TestCase("user", "user123")]
[TestCase("test", "test123")]
[TestCase("admin", "admin123", TestName = "Valid_Admin_Login")]
[TestCase("user", "wrongpassword", TestName = "Invalid_User_Login")]
[TestCase("admin", Category = "Smoke")]
[TestCase("user", Category = "Regression")]
[TestCase(2, 3, ExpectedResult = 5)]
[TestCase(10, 20, ExpectedResult = 30)]

[TestCaseSource(nameof(LoginData))]
public void LoginTest(string user, string pass)
{
    Console.WriteLine(user);
}

public static object[] LoginData =
{
    new object[] { "admin", "admin123" },
    new object[] { "user", "user123" }
};

[Parallelizable(ParallelScope.Fixtures)] // {Run fixture classes in parallel with other fixture classes.} Run fixture classes in parallel.
[Parallelizable(ParallelScope.Self)]  //{This fixture itself may run in parallel with other fixtures.} Run this specific test in parallel.
									  // Applied on Test => This test can run parallel with other tests.
[Parallelizable(ParallelScope.Children)] //Run child tests in parallel.
[Parallelizable(ParallelScope.All)]  //Everything possible in parallel.
assembly: LevelOfParallelism(4)]  //Run maximum 4 tests simultaneously.
[Retry(int)]

What is TestContext?
TestContext provides information about the currently executing test.
CurrentContext = Almost everything starts from 
						=> TestContext.CurrentContext.Test.Name
						=> TestContext.CurrentContext.Test.FullName
						=> TestContext.CurrentContext.Test.ClassName
						=> TestContext.CurrentContext.Test.ID
						=> TestContext.CurrentContext.Test.MethodName
			  => Results
					=> TestContext.CurrentContext.Result.Outcome.Status
						Passed
						Failed
						Skipped
						Inconclusive
						Warning
					=> TestContext.CurrentContext.Result.Message
					=> TestContext.CurrentContext.Result.StackTrace
TestContext.CurrentContext.TestDirectory => Returns execution directory.
TestContext.CurrentContext.WorkDirectory => Returns NUnit working directory.

Assertions: 
Assert.That(actualText, Is.EqualTo("Admin"));
Assert.IsTrue(isVisible);
Assert.IsFalse(isVisible);
Assert.IsNull(user);
Assert.IsNotNull(user);
Assert.That(name, Is.Empty);
Assert.That(name, Is.Not.Empty);
Assert.That(pageTitle, Does.Contain("OrangeHRM"));
Assert.That(pageTitle, Does.StartWith("Orange"));
Assert.That(pageTitle, Does.EndWith("HRM"));
Assert.That(
    pageTitle,
    Is.EqualTo("orangehrm").IgnoreCase);
Assert.Greater(count, 5);
Assert.That(count, Is.GreaterThanOrEqualTo(5));
Assert.That(count, Is.LessThan(100));
Assert.That(age, Is.InRange(18, 60));

List<string> roles = new()
{
    "Admin",
    "ESS",
    "Manager"
};

Assert.That(roles, Does.Contain("Admin"));
         => Collection Count
Assert.That(users.Count, Is.EqualTo(5));
Assert.That(users, Has.Count.EqualTo(5));

Assert.Multiple(() =>
{
    Assert.That(title, Is.EqualTo("Dashboard"));
    Assert.That(url, Is.EqualTo("home"));
    Assert.That(userName, Is.EqualTo("Admin"));
});
		=> Ordered Collections
int[] numbers = {1,2,3,4,5};
Assert.That(numbers, Is.Ordered);

Why do you use ThreadLocal in Selenium?

A solid answer is:

"When tests run in parallel, a static IWebDriver instance becomes shared across multiple threads, causing browsers to overwrite each other and resulting in flaky tests. 
ThreadLocal provides each thread with its own WebDriver instance, ensuring test isolation and safe parallel execution. 
We commonly initialise the driver in SetUp, access it through a DriverFactory property, and clean it up in TearDown."
-------------------------------------------------------------------------------------------------------------------------------------

---------------------------------------------Allure reports---------------------------------------------------------------------------
Adding Nugetpackages: 
Allure.Nunit
Allure.net.commons

Adding Allureconfig.json:
{
  "allure": {
    "directory": "../../../allure-results"
  }
}

Adding properties:
Build action set to "content"
Copy to output directory "copy if newer"

Adding the allure attribute to fixture lelvel: 

    [TestFixture]
    [AllureNUnit]
    [Parallelizable(ParallelScope.All)]
    public class PimTests : BaseTest
    {
        [Test]
        public void VerifyPagination()
        {
		}
To generate and run the report: 
allure generate allure-results --clean -o allure-report
allure open allure-report



Test Metadata Attributes   ================>
[AllureSuite("PIM Module")]
[AllureSubSuite("Employee List")]
[AllureOwner("Siva")]
[AllureSeverity(SeverityLevel.critical)]
			SeverityLevel.blocker
			SeverityLevel.critical
			SeverityLevel.normal
			SeverityLevel.minor
			SeverityLevel.trivial
[AllureTag("Smoke")]
[AllureTag("Regression")]
[AllureFeature("Employee Management")]
[AllureStory("Search Employee")]
[AllureDescription("Verify employee pagination functionality")]
[AllureLink("JIRA-125",
"https://company.atlassian.net/browse/JIRA-125")]
[AllureTms("TC-101")] - Maps to Test Case Number.
[AllureIssue("BUG-201")] - Maps test to known bug.
AllureApi.Step("Launch Browser");

AllureApi.AddAttachment(
    "Failure Screenshot",
    "image/png",
    screenshotBytes
);

AllureApi.AddAttachment(
    "Browser Log",
    "text/plain",
    Encoding.UTF8.GetBytes(logs)
);
---------------------------------------------------------------------------------------------------------------------------------------------------------