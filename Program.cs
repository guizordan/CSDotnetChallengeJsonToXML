using JsonToXML.Models;
using JsonToXML.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<JsonToXmlService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapPost("/api/convert-json-to-xml", (ReportInput input, JsonToXmlService service) =>
{
    var result = service.ProcessRequest(input);
    return Results.Content(result.Content, result.ContentType, result.Encoding);
}).WithName("ConvertJsonToXml");

app.Run();