using Xunit;

using JsonToXML.Models;
using JsonToXML.Services;
using System.Text;
using System.Xml.Linq;

namespace JsonToXml.Tests;

public class JsonToXmlServiceTests
{
    private readonly JsonToXmlService _service;

    public JsonToXmlServiceTests()
    {
        _service = new JsonToXmlService();
    }

    [Fact]
    public void ProcessRequest_ShouldReturnBadRequest_WhenStatusIsNotThree()
    {
        // Arrange
        var input = new ReportInput { Status = 1, TestRun = true, PublishDate = new DateTime(2024, 9, 1) };

        // Act
        var result = _service.ProcessRequest(input);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Equal("Error: Status is not equal to 3.", result.Content);
    }

    [Fact]
    public void ProcessRequest_ShouldReturnBadRequest_WhenPublishDateIsBeforeLimit()
    {
        // Arrange
        var input = new ReportInput { Status = 3, TestRun = true, PublishDate = new DateTime(2024, 8, 23) };

        // Act
        var result = _service.ProcessRequest(input);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Equal("Error: Publish date is before 8/24/2024.", result.Content);
    }

    [Fact]
    public void ProcessRequest_ShouldReturnBadRequest_WhenTestRunIsFalse()
    {
        // Arrange
        var input = new ReportInput { Status = 3, TestRun = false, PublishDate = new DateTime(2024, 9, 1) };

        // Act
        var result = _service.ProcessRequest(input);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
        Assert.Equal("Error: This is not a test run.", result.Content);
    }

    [Fact]
    public void ProcessRequest_ShouldReturnXmlDocument_WhenInputIsValid()
    {
        // Arrange
        var input = new ReportInput
        {
            Status = 3,
            TestRun = true,
            PublishDate = new DateTime(2024, 9, 1),
            Title = "Document for Publication > Some Title",
            ReportMetadata = new ReportMetadata
            {
                ContactSection = new List<ContactSection>
                {
                    new ContactSection
                    {
                        ContactInformation = new List<ContactInformation>
                        {
                            new ContactInformation
                            {
                                Contacts = new List<Contact>
                                {
                                    new Contact { FirstName = "John", LastName = "Doe" }
                                }
                            }
                        }
                    }
                }
            }
        };

        // Act
        var result = _service.ProcessRequest(input);

        // Assert
        Assert.Equal(StatusCodes.Status200OK, result.StatusCode);
        Assert.Equal("application/xml", result.ContentType);
        Assert.Equal(Encoding.UTF8, result.Encoding);
        Assert.NotNull(result.Content);

        // Assert XML content
        var xmlDocument = XDocument.Parse(result.Content);
        Assert.Equal("PublishedItem", xmlDocument.Root.Name.LocalName);
        Assert.Equal("Some Title", xmlDocument.Root.Element("Title").Value);
        Assert.Equal(input.PublishDate.ToString("o"), xmlDocument.Root.Element("PublishedDate").Value);
        Assert.Equal("John", xmlDocument.Root.Element("ContactInformation").Element("PersonGroup").Element("PersonGroupMember").Element("Person").Element("GivenName").Value);
        Assert.Equal("Doe", xmlDocument.Root.Element("ContactInformation").Element("PersonGroup").Element("PersonGroupMember").Element("Person").Element("FamilyName").Value);
    }

    [Fact]
    public void ProcessRequest_ShouldReturnInternalServerError_WhenExceptionOccurs()
    {
        // Arrange
        var input = new ReportInput
        {
            Status = 3,
            TestRun = true,
            PublishDate = new DateTime(2024, 9, 1),
            Title = "Document for Publication > Some Title",
            ReportMetadata = new ReportMetadata // This will cause a NullReferenceException
            {
                ContactSection = new List<ContactSection>() // Empty list to trigger an exception
            }
        };

        // Act
        var result = _service.ProcessRequest(input);

        // Assert
        Assert.Equal(StatusCodes.Status500InternalServerError, result.StatusCode);
        Assert.StartsWith("An internal error occurred:", result.Content);
    }
}