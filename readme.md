# `JsonToXML` Project

This project is a C# API that converts a JSON document into a formatted XML file. It's built using a clean, layered architecture with the .NET 9 Web API and includes a testing suite powered by xUnit.

---

## Architecture Overview

The application is built using **Minimal APIs** in .NET. Its structure is based on a simple, effective design:

- **API Endpoint**: A single `POST` endpoint, `/api/convert-json-to-xml`, is defined to receive the JSON input.
- **Dependency Injection**: The `JsonToXmlService` is registered as a scoped service, which allows the endpoint to access the business logic without tight coupling.
- **Layered Design**: The code is separated into dedicated folders for clarity:
  - `Models`: Defines the data structures for the input and output.
  - `Services`: Contains the core business logic for validation and conversion.
  - `Tests`: Holds the unit tests to verify the service's functionality.

---

## The `JsonToXmlService`

The `JsonToXmlService` handles the core logic of the application. It performs two main functions:

1.  **Input Validation**: It checks the incoming JSON data against specific business rules:

    - `Status` must be `3`.
    - `PublishDate` must be on or after August 24, 2024.
    - `TestRun` must be `true`.
      If any rule is not met, it returns a `400 Bad Request` error.

2.  **XML Generation**: For valid inputs, it uses **LINQ to XML** to programmatically build the XML document. The process is wrapped in a `try...catch` block to handle any unexpected errors during conversion and return a `500 Internal Server Error`.

---

## How to Test

The project includes unit tests and an HTTP file for a complete testing approach.

### Unit Tests

Tests are written using the **xUnit** framework.

- **How to Run**: Navigate to the test project directory (`JsonToXML.Tests`) in your terminal and run `dotnet test`.

### API Testing

The `JsonToXML.http` file provides a simple way to test the API endpoint.

- **How to Use**: With the **REST Client** extension for VS Code, open the file and click the "Send Request" button above any of the defined test cases. The file contains tests for both successful and failure scenarios.
