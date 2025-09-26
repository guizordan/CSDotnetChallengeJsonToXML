using System.Text;
using System.Xml.Linq;
using JsonToXML.Models;

namespace JsonToXML.Services;
public class JsonToXmlService
{
    public ServiceResult ProcessRequest(ReportInput input)
    {
        if (input.Status != 3)
        {
            return new ServiceResult { StatusCode = StatusCodes.Status400BadRequest, Content = "Error: Status is not equal to 3." };
        }

        var publishDateLimit = new DateTime(2024, 8, 24);
        if (input.PublishDate < publishDateLimit)
        {
            return new ServiceResult { StatusCode = StatusCodes.Status400BadRequest, Content = "Error: Publish date is before 8/24/2024." };
        }

        if (input.TestRun == false)
        {
            return new ServiceResult { StatusCode = StatusCodes.Status400BadRequest, Content = "Error: This is not a test run." };
        }

      try
        {
            var publishedItem = new XElement("PublishedItem",
                new XElement("Title", input.Title.Replace("Document for Publication > ", "")),
                new XElement("Countries"),
                new XElement("PublishedDate", input.PublishDate.ToString("o")),
                new XElement("ContactInformation",
                    new XElement("PersonGroup", new XAttribute("sequence", "1"),
                        new XElement("Name", "Analytical Contacts"),
                        new XElement("PersonGroupMember",
                            new XElement("Person",
                                new XElement("FamilyName", input.ReportMetadata.ContactSection[0].ContactInformation[0].Contacts[0].LastName),
                                new XElement("GivenName", input.ReportMetadata.ContactSection[0].ContactInformation[0].Contacts[0].FirstName),
                                new XElement("DisplayName", $"{input.ReportMetadata.ContactSection[0].ContactInformation[0].Contacts[0].FirstName} {input.ReportMetadata.ContactSection[0].ContactInformation[0].Contacts[0].LastName}"),
                                new XElement("JobTitle", "Job Title"),
                                new XElement("ContactInfo",
                                    new XElement("Phone",
                                        new XElement("Number", "1-646-731-2332")
                                    )
                                )
                            )
                        )
                    )
                )
            );

            var xmlDocument = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), publishedItem);

            return new ServiceResult
            {
                Content = xmlDocument.ToString(),
                ContentType = "application/xml",
                Encoding = Encoding.UTF8
            };
        }
        catch (Exception ex)
        {
            return new ServiceResult { StatusCode = StatusCodes.Status500InternalServerError, Content = $"An internal error occurred: {ex.Message}" };
        }
    }
}