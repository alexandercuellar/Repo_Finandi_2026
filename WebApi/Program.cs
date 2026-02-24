using Application;
using Application.Interfaces;
using ExternalServices;
using Microsoft.OpenApi.Models;
using Persistence;
using Shared;
using WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddSharedInfraestructure(builder.Configuration);
builder.Services.AddApplicationLayer();
builder.Services.AddApiVersioningExtension();
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "WebApi",
        Version = "v1"
    });
});

builder.Services.AddHttpClient<IExternalRegionService, ExternalRegionService>((sp,client) =>
{
    var configuration=sp.GetRequiredService<IConfiguration>();
    client.BaseAddress = new Uri(configuration["ExternalApi:BaseUrl"]);
}
);


var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApi v1");
    });
}
app.UseHttpsRedirection();
app.UseErrorHandlerMilldleware();
app.UseAuthorization();
app.MapControllers();
app.Run();

