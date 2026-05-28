using Microsoft.EntityFrameworkCore;
using WorkManagementLite.API.Middlewares;
using WorkManagementLite.Application.Handlers;
using WorkManagementLite.Application.Projects;
using WorkManagementLite.Application.ProjectTasks;
using WorkManagementLite.Infrastructure;
using WorkManagementLite.Infrastructure.Repositories;
using WorkManagementLite.Infrastructure.Session;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddScoped<GlobalExceptionHandlingMiddleware>();
builder.Services.AddScoped<ISessionContext, MockSessionContext>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectTaskRepository, ProjectTaskRepository>();
builder.Services.AddScoped<ProjectHandler>();
builder.Services.AddScoped<ProjectTaskHandler>();
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.MapControllers();

// app.MapGet("/{id}", async (long id, ProjectHandler handler) =>
// {
//     return await handler.GetProjectByIdAsync(id);
// });

// app.MapPost("/projects", async (CreateProjectRequest projectRequest, ProjectHandler handler) =>
// {
//     var response = await handler.CreateProjectAsync(projectRequest);
//     return Results.Created($"/projects/{response.Id}", response);
// });
app.Run();