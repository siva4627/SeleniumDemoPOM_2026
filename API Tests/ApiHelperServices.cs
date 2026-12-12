using NUnit.Framework;
using RestSharp;
using Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.Admin_Module;
using Selenium_POM_2026.API_Tests.API_Models.API_RequestModels.PIM_Module;
using Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.Admin_Module;
using Selenium_POM_2026.API_Tests.API_Models.API_ResponseModels.PIM_Module;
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
            var users = await GetUsersLists();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Post);
            var name = Guid.NewGuid().ToString("N")[..7];
            var body = new CreateUserRequest
            {
                EmpNumber = users.Data[0].Employee.EmpNumber,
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
            request.AddJsonBody(payload);
            var response = await _orangeHrmApi.Client.ExecuteAsync<CreateUsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task<UsersResponse> GetUsersLists()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users", Method.Get);
            var response = await _orangeHrmApi.Client.ExecuteAsync<UsersResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            return response.Data;
        }

        public async Task<GetSpecificUserResponse> GetSpecificUser(int id)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/users/{Id}", Method.Get);
            request.AddUrlSegment("Id", id);
            var response = await _orangeHrmApi.Client.ExecuteAsync<GetSpecificUserResponse>(request);

            return response.Data;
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

        public async Task<EmployeeResponseModel> GetEmployeeList()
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
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
            return response.Data;
        }

        public async Task<GetSepcificEmployeeResponse> GetSpecificEmployee(int id)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/pim/employees/{empId}", Method.Get);
            request.AddUrlSegment("empId", id);
            var response = await _orangeHrmApi.Client.ExecuteAsync<GetSepcificEmployeeResponse>(request);
            Console.WriteLine(response.Data);
            return response.Data;

        }

        public async Task<AddEmployeeResponseModel> CreateEmployee(AddEmployeeRequestModel requestModel)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddEmployeeResponseModel>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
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
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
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
            Assert.That(response, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task DeleteEmployee(int number)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/pim/employees", Method.Delete);
            var body = new
            {
                ids = new[] { number }
            };
            request.AddBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        public async Task<NationalitiesResponseModel> GetNationalities()
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Get);
            request.AddQueryParameter("limit", 50);
            request.AddParameter("offset", 150);
            var response = await _orangeHrmApi.Client.ExecuteAsync<NationalitiesResponseModel>(request);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task<AddNationalitiesResponseModel> CreateNationality(string name)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Post);
            var body = new
            {
                Name = name,
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync<AddNationalitiesResponseModel>(request);
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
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
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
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
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task DeleteNational(int id)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/admin/nationalities", Method.Delete);
            var body = new
            {
                ids = new[] { id }
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var getRequest = new RestRequest("web/index.php/api/v2/admin/nationalities/{id}", Method.Get);
            request.AddUrlSegment("id", id);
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
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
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
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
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
            Assert.That(response.Content, Is.Not.Null);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return response.Data;
        }

        public async Task DeleteCandidate(int id)
        {
            await Initialize();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidates", Method.Delete);
            var body = new
            {
                ids = new[] { id }
            };
            request.AddJsonBody(body);
            var response = await _orangeHrmApi.Client.ExecuteAsync(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null);
        }

        public async Task<Dictionary<int, FileUploadResponse>> UploadFileToACanditate(UploadCandidateAttachmentRequestModel requestModel)
        {
            await Initialize();
            var candidtate = await AddCandidateForUI();
            var request = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            request.AddUrlSegment("id", candidtate.Data.Id);
            request.AddJsonBody(requestModel);
            var response = await _orangeHrmApi.Client.ExecuteAsync<FileUploadResponse>(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Dictionary<int, FileUploadResponse> keyValuePairs = new Dictionary<int, FileUploadResponse>();
            keyValuePairs.Add(candidtate.Data.Id, response.Data);
            return keyValuePairs;
        }

        public async Task<int> DeleteFileFromCandidate(UploadCandidateAttachmentRequestModel requestModel)
        {
            await Initialize();
            var candidtate = await UploadFileToACanditate(requestModel);
            var key = candidtate.Keys.First();
            var deleteRequest = new RestRequest("web/index.php/api/v2/recruitment/candidate/{id}/attachment", Method.Put);
            deleteRequest.AddUrlSegment("id", key);
            var deleteBody = new
            {
                CurrentAttachment = "deleteCurrent"
            };
            deleteRequest.AddJsonBody(deleteBody);
            var deleteResponse = await _orangeHrmApi.Client.ExecuteAsync(deleteRequest);
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            return key;
        }
    }
}
