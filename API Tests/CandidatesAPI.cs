using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    internal class CandidatesApi
    {
        private OrangeHrmApi _orangeHrmApi;
        private ApiHelperServices ApiHelperServices;

        public CandidatesApi()
        {
            _orangeHrmApi = new OrangeHrmApi();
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
                FirstName = Guid.NewGuid().ToString("N")[..6],
                Keywords = "C#, .NET, REST API, SQL",
                LastName = Guid.NewGuid().ToString("N")[..6],
                MiddleName = Guid.NewGuid().ToString("N")[..6],
                VacancyId = null,
            };
            await ApiHelperServices.AddCandidate(request);
        }

        [Test]
        public async Task EditCandidateTest()
        {
            var request = new AddCandidateRequestModel
            {
                Comment = Guid.NewGuid().ToString("N")[..6],
                KeepData = true,
                ContactNumber = "+1-555-019-2834",
                DateOfApplication = "2026-11-29",
                Email = "arjun.sharma@example.com",
                FirstName = Guid.NewGuid().ToString("N")[..6],
                Keywords = Guid.NewGuid().ToString("N")[..6],
                LastName = Guid.NewGuid().ToString("N")[..6],
                MiddleName = Guid.NewGuid().ToString("N")[..6],
                VacancyId = null,
            };
            await ApiHelperServices.EditCandidate(request);
        }

        [Test]
        public async Task DeleteCandidateTest()
        {
            await ApiHelperServices.DeleteCandidate();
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
            await ApiHelperServices.UploadFileToACanditate(request);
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
            await ApiHelperServices.DeleteFileFromCandidate(request);
        }

        public async Task FileHandling()
        {
            int id = await CreateCandidateAndGetId();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            request.AddUrlSegment("id", id);
            string filePath = Path.Combine(AppContext.BaseDirectory, "data.txt");
            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            var fileInfo = new FileInfo(filePath);

            var body = new UploadCandidateAttachmentRequestModel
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
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<FileUploadResponse>(request);
            var data = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data?.Attachment!.FileName, Does.Contain("data.txt"));
            Console.WriteLine(response.ErrorException?.Message);

            var deleteRequest = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            deleteRequest.AddUrlSegment("id", id);
            var deleteBody = new
            {
                CurrentAttachment = "deleteCurrent"
            };
            deleteRequest.AddJsonBody(deleteBody);
            var deleteResponse = await _orangeHrmApi.Client.ExecuteAsync(deleteRequest);
            Console.WriteLine(deleteResponse.StatusCode);
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        public async Task<int> CreateCandidateAndGetId()
        {
            await _orangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Post);
            var body = new AddCandidateRequestModel
            {
                Comment = "Strong background in backend API development.",
                KeepData = true,
                ContactNumber = "9856321470",
                DateOfApplication = "2026-11-29",
                Email = "arjun.sharma@example.com",
                FirstName = Guid.NewGuid().ToString("N")[..6],
                Keywords = "C#, .NET, REST API, SQL",
                LastName = Guid.NewGuid().ToString("N")[..6],
                MiddleName = Guid.NewGuid().ToString("N")[..6],
                VacancyId = null,
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddCandidateResponse>(request);
            int? id = null;
            if (response.IsSuccessful)
            {
                id = response.Data?.Data?.Id;
            }
            return (int)id;
        }
    }
    public class AddCandidateRequestModel
    {
        [JsonPropertyName("comment")]
        public string Comment { get; set; }

        [JsonPropertyName("consentToKeepData")]
        public bool KeepData { get; set; }

        [JsonPropertyName("contactNumber")]
        public string ContactNumber { get; set; }

        [JsonPropertyName("dateOfApplication")]
        public string DateOfApplication { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("keywords")]
        public string Keywords { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("vacancyId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? VacancyId { get; set; }
    }
    public class EditRequestModel
    {
        public AddCandidateRequestModel EditRequest { get; set; }
    }
    public class AddCandidateResponseData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }
    }
    public class AddCandidateResponse
    {
        [JsonPropertyName("data")]
        public AddCandidateResponseData Data { get; set; }
    }
    public class EditCandidateResponse
    {
        [JsonPropertyName("data")]
        public AddCandidateResponseData Data { get; set; }
    }
    public class CandidateListItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string MiddleName { get; set; }

        [JsonPropertyName("vacancy")]
        public Vacancy Vacancy { get; set; }
    }

    public class Vacancy
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("hiringManager")]
        public HiringManager HiringManager { get; set; }
    }

    public class HiringManager
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
    }

    public class MetaCandidate
    {
        [JsonPropertyName("total")]
        public int? Total { get; set; }
    }

    public class GetCandidateResponseModel
    {
        [JsonPropertyName("data")]
        public List<CandidateListItem> Data { get; set; }

        [JsonPropertyName("meta")]
        public MetaCandidate Meta { get; set; }
    }

    public class CandidateAttachmentModel
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("size")]
        public long Size { get; set; }

        [JsonPropertyName("base64")]
        public string Base64 { get; set; } = string.Empty;
    }
    public class UploadCandidateAttachmentRequestModel
    {
        [JsonPropertyName("attachment")]
        public CandidateAttachmentModel Attachment { get; set; } = new();

        [JsonPropertyName("currentAttachment")]
        public string CurrentAttachment { get; set; } = "replaceCurrent";
    }

    public class FileUploadResponse
    {
        [JsonPropertyName("data")]
        public CandidateAttachmentData Data { get; set; }
    }

    public class CandidateAttachmentData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("candidateId")]
        public int CandidateId { get; set; }

        [JsonPropertyName("attachment")]
        public Attachment Attachment { get; set; }
    }
    public class Attachment
    {
        [JsonPropertyName("fileName")]
        public string FileName { get; set; }

        [JsonPropertyName("fileType")]
        public string FileType { get; set; }

        [JsonPropertyName("fileSize")]
        public string FileSize { get; set; }
    }
}
