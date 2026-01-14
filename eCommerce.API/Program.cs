using eCommerce.API.Middlewares;
using eCommerce.Core;
using eCommerce.Core.Mappers;
using eCommerce.Infrastructure;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using System.Text.Json.Serialization;
var builder = WebApplication.CreateBuilder(args);

//Add Infrastructure services
builder.Services.AddInfrastructure();
builder.Services.AddCore();

// Add controllers to the service collection
builder.Services.AddControllers().AddJsonOptions(options => {
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddAutoMapper(typeof(ApplicationUserMappingProfile).Assembly);

//FluentValidations
builder.Services.AddFluentValidationAutoValidation();

// Add API Explorer for Swagger
builder.Services.AddEndpointsApiExplorer();
// add swagger generation
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>

{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
var app = builder.Build();
app.MapGet("/", () => "App is running");

app.UseExceptionHandlingMiddleware();

//Routing
app.UseRouting();
app.UseCors();
//swagger
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting(); // Ensure routing is before Swagger

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
