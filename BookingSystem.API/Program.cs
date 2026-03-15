using BookingSystem.API.Middleware;
using BookingSystem.Application.Factories;
using BookingSystem.Application.Interfaces.Clients;
using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Application.Interfaces.Services;
using BookingSystem.Application.ServiceImplementation;
using BookingSystem.Application.Strategies;
using BookingSystem.Infrastructure.Clients;
using BookingSystem.Infrastructure.Storage;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
}); ;
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<InMemoryDataStore, MemoryDataStore>();

var baseUri = builder.Configuration["ClientAPI:BaseUrl"];

builder.Services.AddHttpClient<IHotelClient, HotelClient>(c => c.BaseAddress = new Uri(baseUri));
builder.Services.AddHttpClient<IFlightClient, FlightClient>(c => c.BaseAddress = new Uri(baseUri));

builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ISearchStrategy, HotelOnlyStrategy>();
builder.Services.AddScoped<ISearchStrategy, HotelAndFlightStrategy>();
builder.Services.AddScoped<ISearchStrategy, LastMinuteStrategy>();
builder.Services.AddScoped<SearchStrategyFactory>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
