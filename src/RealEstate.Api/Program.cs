using FluentValidation.AspNetCore;
using RealEstate.Api.Middleware;
using RealEstate.Application;
using RealEstate.Application.Validators;
using RealEstate.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
.AddApplication()
.AddInfrastructure(
    builder.Configuration.GetConnectionString("MongoDb")!,
    "RealEstateDb"
);

builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<PropertyDtoValidator>());

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseGlobalErrorHandler();

app.UseCors("AllowAll");

app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
