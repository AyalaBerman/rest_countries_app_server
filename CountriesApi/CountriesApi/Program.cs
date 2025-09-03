using CountriesApi.Repositories;
using CountriesApi.Services;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost",
        policy =>
        {
            policy.WithOrigins("http://localhost:5174")
             .AllowAnyHeader()
             .AllowAnyMethod();
        });
        
    //options.AddDefaultPolicy(policy =>
    //    policy.WithOrigins("http://localhost:5174")
    //          .AllowAnyHeader()
    //          .AllowAnyMethod());
});


builder.Services.AddHttpClient<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddMemoryCache();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowLocalhost");

app.MapControllers();

app.Run();
