using HmctsTaskManager.BLL.Interfaces;
using HmctsTaskManager.BLL.Services;
using HmctsTaskManager.DAL.Interfaces;
using HmctsTaskManager.DAL.Repositories;
using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "HMCTS Task Manager API", Version = "v1" });
});

// Register our services for dependency injection
// IDbConnection factory (per scope) using configured connection string
builder.Services.AddScoped<Func<IDbConnection>>(_ => () => new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ITaskRepository, DapperTaskRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

// Add CORS policy for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HMCTS Task Manager API v1");
        c.RoutePrefix = "swagger"; // Serve Swagger UI at /swagger
    });
    app.UseCors("AllowAll");
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
