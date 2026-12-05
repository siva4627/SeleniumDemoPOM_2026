using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json.Serialization;

namespace Selenium_POM_2026.API_Tests
{
    internal class CandidatesAPI
    {
        private OrangeHrmApi OrangeHrmApi;

        public CandidatesAPI()
        {
            OrangeHrmApi = new OrangeHrmApi();
        }

        [Test]
        public async Task ValidateAddCanditate()
        {
            await OrangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Post);
            var body = new AddCanditateRequestModel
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
            var response = await OrangeHrmApi.restClient.ExecuteAsync<AddCandidateResponse>(request);
            Console.WriteLine(response.Content);
            Assert.That(response.Content, Is.Not.Null);
            var canditateData = response.Data?.data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(canditateData!.FirstName, Is.EqualTo(body.FirstName));
            Assert.That(canditateData.LastName, Is.EqualTo(body.LastName));
            Assert.That(canditateData.Email, Is.EqualTo(body.Email));
        }

        [Test]
        public async Task ValidateEditCanditate()
        {
            int id = await CreateCandidateAndGetID();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates/{id}", Method.Put);
            request.AddUrlSegment("id", id);
            var body = new AddCanditateRequestModel
            {
                Comment = "Guid.NewGuid().ToString(\"N\")[..6]",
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
            request.AddBody(body);
            var response = await OrangeHrmApi.restClient.ExecuteAsync<EditCandidateResponse>(request);
            Console.WriteLine(response.Content);
            Assert.That(response.Content, Is.Not.Null);
            var canditateData = response.Data?.data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(canditateData!.FirstName, Is.EqualTo(body.FirstName));
            Assert.That(canditateData.LastName, Is.EqualTo(body.LastName));
            Assert.That(canditateData.Email, Is.EqualTo(body.Email));
        }

        [Test]
        public async Task GetCandidateList()
        {
            await OrangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Get);
            request.AddParameter("limit", 50);    // is similar to AddQueryParameter
            request.AddParameter("offset", 0);    //Prefer AddQueryParameter for readability
            request.AddParameter("model", "list");
            request.AddParameter("sortField", "candidate.dateOfApplication");
            request.AddParameter("sortOrder", "DESC");
            var response = await OrangeHrmApi.restClient.ExecuteAsync<GetCandidateResponseModel>(request);
            var data = response.Data?.data;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Console.WriteLine(response.Data?.Meta?.Total.ToString());
            Console.WriteLine(response.StatusCode);
        }

        [Test]
        public async Task DeleteCandidate()
        {
            int id = await CreateCandidateAndGetID();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Delete);
            var body = new
            {
                ids = new[] { id }
            };
            request.AddJsonBody(body);
            var response = await OrangeHrmApi.restClient.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
        }

        [Test]
        public async Task FileHandling()
        {
            int id = await CreateCandidateAndGetID();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            request.AddUrlSegment("id", id);
            Console.WriteLine(id);
            //string filePath = @"C:\Users\siva.mohan\OneDrive\Desktop\data.txt";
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
            var response = await OrangeHrmApi.restClient.ExecuteAsync<FileUploadResponse>(request);
            var data = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data?.Attachment!.FileName, Does.Contain("data.txt"));
            Console.WriteLine(response.ErrorException?.Message);

            //Try to delete
            var deleteRequest = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            deleteRequest.AddUrlSegment("id", id);
            var deleteBody = new
            {
                CurrentAttachment = "deleteCurrent"
            };
            deleteRequest.AddJsonBody(deleteBody);
            var Deleteresponse = await OrangeHrmApi.restClient.ExecuteAsync(deleteRequest);
            Console.WriteLine(Deleteresponse.StatusCode);
            Assert.That(Deleteresponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task TestMultipartUpload_Petstore()
        {
            var client = new RestClient("https://petstore.swagger.io/v2");
            var request = new RestRequest("pet/{petId}/uploadImage", Method.Post);
            request.AddUrlSegment("petId", 1);

            //string filePath = @"C:\Users\siva.mohan\OneDrive\Desktop\data.txt";
            string filePath = Path.Combine(AppContext.BaseDirectory, "data.txt");
            request.AddFile("file", filePath);
            request.AddParameter("additionalMetadata", "Candidate document test");

            var response = await client.ExecuteAsync(request);
            Console.WriteLine(response.StatusCode);
            Console.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        public async Task<int> CreateCandidateAndGetID()
        {
            await OrangeHrmApi.Login();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Post);
            var body = new AddCanditateRequestModel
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
            var response = await OrangeHrmApi.restClient.ExecuteAsync<AddCandidateResponse>(request);
            int? id = null;
            if (response.IsSuccessful)
            {
                id = response.Data.data.Id;
            }
            return (int)id;
        }
    }
    public class AddCanditateRequestModel
    {
        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        [JsonPropertyName("consentToKeepData")]
        public bool KeepData { get; set; }

        [JsonPropertyName("contactNumber")]
        public string? ContactNumber { get; set;}

        [JsonPropertyName("dateOfApplication")]
        public string? DateOfApplication { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("keywords")]
        public string? Keywords { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string? MiddleName { get; set; }

        [JsonPropertyName("vacancyId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? VacancyId { get; set; }
    }
    public class EditRequestModel 
    {
        public AddCanditateRequestModel? EditRequest { get; set; } 
    }
    public class AddCanditateResponseModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string? MiddleName { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }
    }
    public class AddCandidateResponse
    {
        [JsonPropertyName("data")]
        public AddCanditateResponseModel? data { get; set; }
    }
    public class EditCandidateResponse
    {
        public AddCanditateResponseModel? data { get; set; }
    }
    public class GetCanditateList
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("firstName")]
        public string? FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string? LastName { get; set; }

        [JsonPropertyName("middleName")]
        public string? MiddleName { get; set; }

        [JsonPropertyName("vacancy")]
        public Vacancy? Vacancy { get; set; }
    }
    
    public class Vacancy
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("hiringManager")]
        public HiringManager? HiringManager { get; set; }
    }

    public class HiringManager
    {
        [JsonPropertyName("firstName")]
        public string? FirstName {  get; set; }
    }

    public class MetaCandidtate
    {
        [JsonPropertyName("total")]
        public int? Total { get; set; }
    }

    public class GetCandidateResponseModel
    {
        [JsonPropertyName("data")]
        public List<GetCanditateList>? data { get; set; }

        [JsonPropertyName("meta")]
        public MetaCandidtate? Meta { get; set; }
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
        public CandidateAttachmentModel? Attachment { get; set; } = new();

        [JsonPropertyName("currentAttachment")]
        public string CurrentAttachment { get; set; } = "replaceCurrent";
    }

    public class FileUploadResponse
    {
        [JsonPropertyName("data")]
        public CandidateAttachmentData? Data { get; set; }
    }

    public class CandidateAttachmentData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("candidateId")]
        public int CandidateId { get; set; }

        [JsonPropertyName("attachment")]
        public Attachment? Attachment { get; set; }
    }
    public class Attachment
    {
        [JsonPropertyName("fileName")]
        public string? FileName { get; set; }

        [JsonPropertyName("fileType")]
        public string? FileType { get; set; }

        [JsonPropertyName("fileSize")]
        public string? FileSize { get; set; }
    }
}
