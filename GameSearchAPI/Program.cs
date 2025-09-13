using GameSearchAPI.Data;
using GameSearchAPI.Interfaces;
using GameSearchAPI.Services;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);


#region DB CONTEXT ACESS

builder.Services.AddDbContext<GameDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IGameDatabaseService, GameDatabaseService>();

#endregion


#region EXTERNAL API ACESS 

var baseUrl = builder.Configuration["ExternalGameAPI:BaseUrl"];

builder.Services.AddHttpClient<IExternalGameApiService, ExternalGameApiService>(client =>
{
    client.BaseAddress = new Uri(baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/");
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.DefaultRequestHeaders.Add("User-Agent", "CSharpApp"); // evita HTML de erro
});


#endregion


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
