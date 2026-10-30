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
-------------------------------------------------------------------------------------------------------------------------------------

