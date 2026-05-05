using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Semester2class3.Data;
using Semester2class3.Data.Entities;
using Semester2class3.Implementation.Interface;
using Semester2class3.Implementation.Services;
using Semester2class3.Middleware;
using Semester2class3.Models; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

// Enables controller support (for APIs)
builder.Services.AddControllers();

// Swagger services for API documentation and testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





// Bind "Student" section from appsettings.json to Student class
builder.Services.Configure<StudentModel>(
    builder.Configuration.GetSection("Student")
);

builder.Services.AddDbContext <AppDbContext>(
    //To use postgres UseNpgSql is added, options is used for json, adding connectionstring
(options) => { options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")); } 
    );


builder.Services.AddScoped<IModuleInterface, ModuleService>();
builder.Services.AddScoped<IAuthInterface, AuthService>();

builder.Services.AddIdentity<User, IdentityRole<long>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddCors(options =>
{
    // Development - open to all origins
    options.AddPolicy("all", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();



// Configure HTTP request pipeline

if (app.Environment.IsDevelopment())
{
    // Enable Swagger only in development mode
    app.UseSwagger();
    app.UseSwaggerUI();

    

}

app.UseCors("all");

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

app.UseMiddleware<RequestLoggerMIddleware>();

app.UseAuthentication();

// Authorization middleware
app.UseAuthorization();


// Map controller routes
app.MapControllers();


// Run the application
app.Run();