using NUnit.Framework;
using RestSharp;
using System.Net;

namespace Selenium_POM_2026.API_Tests
{
    internal class ApiHelperServices
    {
        private OrangeHrmApi _orangeHrmApi;
        public ApiHelperServices()
        {
            _orangeHrmApi = new OrangeHrmApi();
        }

        public async Task Initialize()
        {
            await _orangeHrmApi.Login();
        }

        public async Task<CreateUsersResponse> CreateUserForUITest()
        {
            await Initialize();
            int eNumber = await GetUsersLists();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = Guid.NewGuid().ToString();
            var body = new CreateUserRequest
            {
                EmpNumber = eNumber,
                Password = "Wolters@123",
                Status = true,
                UserRoleId = 2,
                UserName = name
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task<CreateUsersResponse> CreateUser(CreateUserRequest payload)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = Guid.NewGuid().ToString();
            request.AddJsonBody(payload);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            return response.Data;
        }

        public async Task<int> GetUsersLists()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var response = await _orangeHrmApi.Client.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            int employeeNumber = 0;
            if (response.IsSuccessful && response?.Data?.Meta?.Total > 0)
            {
                employeeNumber = (int)response.Data?.Data[0].Employee!.EmpNumber!;
            }
            return employeeNumber;
        }

        public async Task<CreateUsersResponse> UpdateUser(int id, UpdateUserRequestModel updateUserRequest)
        {
            await Initialize();
            var request = new RestRequest($"web/index.php/api/v2/admin/users/{id}", Method.Put);
            request.AddJsonBody(updateUserRequest);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task DeleteUser(int id)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            var reqBody = new DeleteUsersRequest
            {
                Ids = new[] { id }
            };
            request.AddJsonBody(reqBody);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        public async Task GetEmployeeList()
        {
            await Initialize();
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

        public async Task<AddEmployeeResponseModel> CreateEmployee(AddEmployeeRequestModel requestModel)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddEmployeeResponseModel>(request);
            var data = response.Data?.Data!;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(data.EmployeeId, Is.EqualTo(requestModel.EmployeeId));
            Assert.That(data.FirstName, Is.EqualTo(requestModel.FirstName));
            Assert.That(data.LastName, Is.EqualTo(requestModel.LastName));
            return response.Data;
        }

        public async Task<AddEmployeeResponseModel> CreateEmployeeForUITest()
        {
            await Initialize();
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
            return response.Data;
        }
        public async Task<UpdateResponseModel> UpdateEmployee(UpdateRequestModel requestModel)
        {
            await Initialize();
            var emp = await CreateEmployeeForUITest();
            var request = new RestRequest("web/index.php/api/v2/pim/employees/{empNumber}/personal-details", Method.Put);
            request.AddUrlSegment("empNumber", emp.Data.EmpNumber);
            request.AddBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<UpdateResponseModel>(request);
            Console.WriteLine(response.Content);
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Data!.Gender.ToString(), Is.EqualTo(requestModel.Gender));
            Assert.That(response.Data?.Data!.FirstName, Is.EqualTo(requestModel.FirstName));
            return response.Data;
        }

        public async Task DeleteEmployee()
        {
            await Initialize();
            var emp = await CreateEmployeeForUITest();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Delete);
            var body = new
            {
                ids = new[] { emp.Data.EmpNumber }
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        public async Task GetNationalities()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Get);
            request.AddQueryParameter("limit", 50);
            request.AddParameter("offset", 150);
            var response = await _orangeHrmApi.Client.ExecuteAsync<NationalitiesResponseModel>(request);
            var data = response.Data!.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data[0].Name, Is.Not.Null);
            Assert.That(response.Data?.Meta!.Total, Is.GreaterThan(0));
        }

        public async Task CreateNationality(string name)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Post);
            var body = new
            {
                Name = name,
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddNationalitiesResponseModel>(request);
            var data = response.Data!.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.Name, Is.EqualTo(body.Name));
            Assert.That(data.Id, Is.GreaterThan(0));
        }

        public async Task<AddNationalitiesResponseModel> CreateNationalityForUI()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Post);
            var body = new
            {
                Name = Guid.NewGuid().ToString(),
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddNationalitiesResponseModel>(request);
            var data = response.Data!.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.Name, Is.EqualTo(body.Name));
            Assert.That(data.Id, Is.GreaterThan(0));
            return response.Data;
        }

        public async Task<EditNationalResponseModel> EditNationality(string name)
        {
            await Initialize();
            var result = await CreateNationalityForUI();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities/{id}", Method.Put);
            request.AddUrlSegment("id", result.Data.Id);
            var body = new
            {
                Name = name
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<EditNationalResponseModel>(request);
            var data = response.Data!.Data!;
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data.Name, Is.EqualTo(body.Name));
            return response.Data;
        }

        public async Task DeleteNational()
        {
            await Initialize();
            var result = await CreateNationalityForUI();
            Console.WriteLine(result.Data.Id);
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Delete);
            var body = new
            {
                ids = new[] { result.Data.Id }
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var getRequest = new RestRequest("web/index.php/api/v2/admin/nationalities/{id}", Method.Get);
            request.AddUrlSegment("id", result.Data.Id);
            var getResponse = await _orangeHrmApi.Client.ExecuteAsync(getRequest);
            Console.WriteLine(getResponse.StatusCode);
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));
        }

        public async Task<GetCandidateResponseModel> GetCandidateList()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Get);
            request.AddParameter("limit", 50);    // is similar to AddQueryParameter
            request.AddParameter("offset", 0);    //Prefer AddQueryParameter for readability
            request.AddParameter("model", "list");
            request.AddParameter("sortField", "candidate.dateOfApplication");
            request.AddParameter("sortOrder", "DESC");
            var response = await _orangeHrmApi.Client.ExecuteAsync<GetCandidateResponseModel>(request);
            var data = response.Data?.Data;
            Assert.That(response, Is.Not.Null);
            Assert.That(response!.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task<AddCandidateResponse> AddCandidate(AddCandidateRequestModel requestModel)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Post);
            request.AddBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddCandidateResponse>(request);
            Console.WriteLine(response.Content);
            Assert.That(response.Content, Is.Not.Null);
            var candidateData = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(candidateData!.FirstName, Is.EqualTo(requestModel.FirstName));
            Assert.That(candidateData.LastName, Is.EqualTo(requestModel.LastName));
            Assert.That(candidateData.Email, Is.EqualTo(requestModel.Email));
            return response.Data;
        }

        public async Task<AddCandidateResponse> AddCandidateForUI()
        {
            await Initialize();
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
            Console.WriteLine(response.Content);
            Assert.That(response.Content, Is.Not.Null);
            var candidateData = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(candidateData!.FirstName, Is.EqualTo(body.FirstName));
            Assert.That(candidateData.LastName, Is.EqualTo(body.LastName));
            Assert.That(candidateData.Email, Is.EqualTo(body.Email));
            return response.Data;
        }

        public async Task<EditCandidateResponse> EditCandidate(AddCandidateRequestModel requestModel)
        {
            await Initialize();
            var candidate = await AddCandidateForUI();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates/{id}", Method.Put);
            request.AddUrlSegment("id", candidate.Data.Id);
            request.AddBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<EditCandidateResponse>(request);
            Console.WriteLine(response.Content);
            Assert.That(response.Content, Is.Not.Null);
            var candidateData = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(candidateData!.FirstName, Is.EqualTo(requestModel.FirstName));
            Assert.That(candidateData.LastName, Is.EqualTo(requestModel.LastName));
            Assert.That(candidateData.Email, Is.EqualTo(requestModel.Email));
            return response.Data;
        }

        public async Task DeleteCandidate()
        {
            await Initialize();
            var candidate = await AddCandidateForUI();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Delete);
            var body = new
            {
                ids = new[] { candidate.Data.Id }
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
        }

        public async Task<FileUploadResponse> UploadFileToACanditate(UploadCandidateAttachmentRequestModel requestModel)
        {
            await Initialize();
            var candidtate = await AddCandidateForUI();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            request.AddUrlSegment("id", candidtate.Data.Id);
            request.AddJsonBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<FileUploadResponse>(request);
            var data = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data?.Attachment!.FileName, Does.Contain("data.txt"));
            return response.Data;
        }

        public async Task<Dictionary<int, FileUploadResponse>> UploadFileToACanditateToDict(UploadCandidateAttachmentRequestModel requestModel)
        {
            await Initialize();
            var candidtate = await AddCandidateForUI();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            request.AddUrlSegment("id", candidtate.Data.Id);
            request.AddJsonBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<FileUploadResponse>(request);
            var data = response.Data?.Data;
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(data?.Attachment!.FileName, Does.Contain("data.txt"));
            Dictionary<int, FileUploadResponse> keyValuePairs = new Dictionary<int, FileUploadResponse>();
            keyValuePairs.Add(candidtate.Data.Id, response.Data);
            return keyValuePairs;
        }

        public async Task DeleteFileFromCandidate(UploadCandidateAttachmentRequestModel requestModel)
        {
            await Initialize();
            var candidtate = await UploadFileToACanditateToDict(requestModel);
            var key = candidtate.Keys.First();
            var value = candidtate[key];
            var deleteRequest = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            deleteRequest.AddUrlSegment("id", key);
            var deleteBody = new
            {
                CurrentAttachment = "deleteCurrent"
            };
            deleteRequest.AddJsonBody(deleteBody);
            var deleteResponse = await _orangeHrmApi.Client.ExecuteAsync(deleteRequest);
            Console.WriteLine(deleteResponse.StatusCode);
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }
    }
}
