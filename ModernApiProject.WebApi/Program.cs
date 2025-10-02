using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ModernApiProject.Data;
using ModernApiProject.Repositories;
using ModernApiProject.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ModernApiProject", Version = "v1" });
});

// Configure DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 21))));

// Register repositories
builder.Services.AddScoped<IDepartmentsRepository, DepartmentsRepository>();
builder.Services.AddScoped<IEmployeesRepository, EmployeesRepository>();
builder.Services.AddScoped<IProjectsRepository, ProjectsRepository>();
builder.Services.AddScoped<IEmployeeProjectsRepository, EmployeeProjectsRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();

// Register services
builder.Services.AddScoped<IDepartmentMgmtPkgService, DepartmentMgmtPkgService>();
builder.Services.AddScoped<IProjectMgmtPkgService, ProjectMgmtPkgService>();
builder.Services.AddScoped<ISimpleEmployeeMgmtPkgService, SimpleEmployeeMgmtPkgService>();
builder.Services.AddScoped<IStandaloneService, StandaloneService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ModernApiProject v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
