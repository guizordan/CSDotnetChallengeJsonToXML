namespace JsonToXML.Models;

public class ReportInput
{
    public string Id { get; set; }
    public ReportMetadata ReportMetadata { get; set; }
    public List<string> CountryIds { get; set; }
    public string Title { get; set; }
    public DateTime PublishDate { get; set; }
    public int Status { get; set; }
    public bool TestRun { get; set; }
}

public class ReportMetadata
{
    public string Title { get; set; }
    public List<ContactSection> ContactSection { get; set; }
}

public class ContactSection
{
    public List<ContactInformation> ContactInformation { get; set; }
}

public class ContactInformation
{
    public string ContactHeader { get; set; }
    public List<Contact> Contacts { get; set; }
}

public class Contact
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Title { get; set; }
    public string PhoneNumber { get; set; }
    public string Accreditation { get; set; }
}