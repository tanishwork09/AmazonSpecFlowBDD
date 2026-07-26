# RestSharp Layered API Framework

## Execution flow

```text
ApiCrud.feature
      |
      v
Steps/ApiCrudSteps.cs
      |
      v
Api/Services/PostService.cs
      |
      v
Api/Clients/RestApiClient.cs
      |
      v
JSONPlaceholder REST API
```

The response travels back through the same layers and is stored in
`ApiScenarioContext`. The validator classes then perform the assertions.

## Folder responsibilities

| Folder | Responsibility |
|---|---|
| `Api/Clients` | Owns and reuses the RestSharp `RestClient`; sends requests. |
| `Api/Configuration` | Holds API base URL and timeout settings. |
| `Api/Context` | Stores the latest raw response and deserialized response for the current scenario. |
| `Api/Endpoints` | Stores resource paths such as `posts` and `posts/{id}`. |
| `Api/Requests` | Contains request-body classes used by POST and PUT. |
| `Api/Responses` | Contains classes used to deserialize API response JSON. |
| `Api/Services` | Builds endpoint-specific RestSharp requests and calls the client. |
| `Api/Validators` | Validates request data, HTTP results, and response-body fields. |
| `Steps` | Converts Gherkin steps into calls to the service and validators. |

## Why request and response models are separate

`CreatePostRequest` does not contain an `Id`, because the server creates the
new ID. `UpdatePostRequest` includes an `Id`, because the existing resource is
being replaced. `PostResponse` represents the JSON returned by the API.

## Configuration

The API configuration is in `Config/appsettings.json`:

```json
"Api": {
  "BaseUrl": "https://jsonplaceholder.typicode.com/",
  "TimeoutSeconds": 30
}
```

## Run only API scenarios

```powershell
dotnet clean
dotnet restore
dotnet build
dotnet test --filter "TestCategory=Api"
```

## Main relationship between classes

```text
ApiCrudSteps
  creates request DTO
  calls IPostService

PostService
  validates request DTO
  creates RestRequest
  calls IRestApiClient

RestApiClient
  executes RestRequest through RestClient
  returns RestResponse or RestResponse<PostResponse>

ApiScenarioContext
  stores the returned response

ApiResponseValidator / PostResponseValidator
  perform NUnit assertions
```
