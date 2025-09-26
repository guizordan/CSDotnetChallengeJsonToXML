namespace JsonToXML.Models;

public class ServiceResult
{
    public string Content { get; set; }
    public string ContentType { get; set; }
    public System.Text.Encoding Encoding { get; set; }
    public int StatusCode { get; set; } = StatusCodes.Status200OK;
}