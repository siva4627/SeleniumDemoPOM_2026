using Allure.NUnit;
using NUnit.Framework;
using Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module;
using Selenium_POM_2026.Utilities;

namespace Selenium_POM_2026.API_Tests
{
    [AllureNUnit]
    [TestFixture]
    [NUnit.Framework.Category("API")]
    internal class CandidatesApi
    {
        private ApiHelperServices ApiHelperServices;

        public CandidatesApi()
        {
            ApiHelperServices = new ApiHelperServices();
        }

        [Test]
        public async Task CandidateListTest()
        {
            await ApiHelperServices.GetCandidateList();
        }

        [Test]
        public async Task AddCandidateTest()
        {
            var request = new AddCandidateRequestModel
            {
                Comment = "Strong background in backend API development.",
                KeepData = true,
                ContactNumber = "9856321470",
                DateOfApplication = "2026-11-29",
                Email = "arjun.sharma@example.com",
                FirstName = TestHelper.GetRandomString(6),
                Keywords = "C#, .NET, REST API, SQL",
                LastName = TestHelper.GetRandomString(6),
                MiddleName = TestHelper.GetRandomString(6),
                VacancyId = null,
            };
            var candidate = await ApiHelperServices.AddCandidate(request);
            Assert.That(candidate.Data.FirstName, Is.EqualTo(request.FirstName));
            Assert.That(candidate.Data.LastName, Is.EqualTo(request.LastName));
            Assert.That(candidate.Data.Email, Is.EqualTo(request.Email));
            //Cleanup 
            await ApiHelperServices.DeleteCandidate(candidate.Data.Id);
        }

        [Test]
        public async Task EditCandidateTest()
        {
            var request = new AddCandidateRequestModel
            {
                Comment = TestHelper.GetRandomString(6),
                KeepData = true,
                ContactNumber = "+1-555-019-2834",
                DateOfApplication = "2026-11-29",
                Email = "arjun.sharma@example.com",
                FirstName = TestHelper.GetRandomString(6),
                Keywords = TestHelper.GetRandomString(6),
                LastName = TestHelper.GetRandomString(6),
                MiddleName = TestHelper.GetRandomString(6),
                VacancyId = null,
            };
            var candidate = await ApiHelperServices.EditCandidate(request);
            await ApiHelperServices.DeleteCandidate(candidate.Data.Id);
        }

        [Test]
        public async Task DeleteCandidateTest()
        {
            var candidate = await ApiHelperServices.AddCandidateForUI();
            await ApiHelperServices.DeleteCandidate(candidate.Data.Id);
        }

        [Test]
        public async Task UpoloadFileTest()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "data.txt");
            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            var fileInfo = new FileInfo(filePath);
            var request = new UploadCandidateAttachmentRequestModel
            {
                Attachment = new CandidateAttachmentModel
                {
                    Base64 = Convert.ToBase64String(fileBytes),
                    Type = "text/plain",
                    Size = fileInfo.Length,
                    Name = fileInfo.Name,
                },
                CurrentAttachment = "replaceCurrent"
            };
            var candidate = await ApiHelperServices.UploadFileToACanditate(request);
            var key = candidate.Keys.First();
            var value = candidate[key];
            Assert.That(value.Data.Attachment.FileName, Does.Contain("data.txt"));
            //cleanup 
            await ApiHelperServices.DeleteCandidate(key);

        }

        [Test]
        public async Task DeleteFileTest()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "data.txt");
            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            var fileInfo = new FileInfo(filePath);
            var request = new UploadCandidateAttachmentRequestModel
            {
                Attachment = new CandidateAttachmentModel
                {
                    Base64 = Convert.ToBase64String(fileBytes),
                    Type = "text/plain",
                    Size = fileInfo.Length,
                    Name = fileInfo.Name,
                },
                CurrentAttachment = "replaceCurrent"
            };
            var candidate = await ApiHelperServices.DeleteFileFromCandidate(request);
            //cleanup 
            await ApiHelperServices.DeleteCandidate(candidate);
        }
    }
}
