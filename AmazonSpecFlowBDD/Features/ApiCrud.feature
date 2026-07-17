@Api
@RestSharp
Feature: REST API CRUD testing with RestSharp

  Validate GET, POST, PUT and DELETE operations
  using a public demo REST API.

  @Positive
  Scenario: Get an existing post
    When I send a GET request for post 1
    Then the API status code should be 200
    And the returned post id should be 1

  @Positive
  Scenario: Create a new post
    When I create a post with title "RestSharp demo", body "Created from SpecFlow" and user id 1
    Then the API status code should be 201
    And the returned post title should be "RestSharp demo"
    And the returned post body should be "Created from SpecFlow"

  @Positive
  Scenario: Update an existing post
    When I update post 1 with title "Updated title", body "Updated body" and user id 1
    Then the API status code should be 200
    And the returned post id should be 1
    And the returned post title should be "Updated title"
    And the returned post body should be "Updated body"

  @Positive
  Scenario: Delete an existing post
    When I delete post 1
    Then the API status code should be 200

  @Negative
  Scenario: Get a post that does not exist
    When I send a GET request for post 999999
    Then the API status code should be 404