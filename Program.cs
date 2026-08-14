using System.Text.Json;
using System.Text.Json.Serialization;
using InterviewPayloadParser.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddScoped<IContentParser, CsvContentParser>();
builder.Services.AddScoped<IContentParser, InternalJsonParser>();
builder.Services.AddScoped<ContentParser>();

var app = builder.Build();

app.MapControllers();

app.Run();
