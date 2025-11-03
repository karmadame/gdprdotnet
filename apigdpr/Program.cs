using System.Text.Json;
using apigdpr.Domain;
using apigdpr.Transversal;
using Microsoft.Extensions.Compliance.Classification;
using Microsoft.Extensions.Compliance.Redaction;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(options =>
{
    options.JsonWriterOptions = new JsonWriterOptions()
    {
        Indented = true
    };
});   


builder.Logging.EnableRedaction();
builder.Services.AddRedaction(options =>
{
    options.SetRedactor<ErasingRedactor>(new DataClassificationSet(GdprTaxonomy.SensitiveData)); //Protege correo
    options.SetHmacRedactor(opt =>
    {
        opt.Key = Convert.ToBase64String("jkgkfgfjgkfjkgjkfjgk96895869586958kjgfjgkfjkgfjkgjfkgjfkgjfkgjk948934893489"u8);
        opt.KeyId = 666;
    }, new DataClassificationSet(GdprTaxonomy.PiiData)); //Protege nombre
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/clientes", (Cliente cliente, ILogger<Program> logger) =>
    {
        logger.LogInfoClienteCreado(cliente);
        return cliente;
    })
    .WithName("Clientes");

app.Run();
