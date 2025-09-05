using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OnlineCourse.Data;
using OnlineCourse.Interface;
using OnlineCourse.Mapping;
using OnlineCourse.Repository;
using OnlineCourseConstants;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My Web API", Version = "v1" });

    // Định nghĩa cấu hình bảo mật cho Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    // Áp dụng cấu hình bảo mật cho tất cả các API
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthorization(options =>
{
    // User
    options.AddPolicy(Permissions.ViewUsers, policy =>
        policy.RequireClaim("Permission", Permissions.ViewUsers));
    options.AddPolicy(Permissions.CreateUsers, policy =>
        policy.RequireClaim("Permission", Permissions.CreateUsers));
    options.AddPolicy(Permissions.EditUsers, policy =>
        policy.RequireClaim("Permission", Permissions.EditUsers));
    options.AddPolicy(Permissions.DeleteUsers, policy =>
        policy.RequireClaim("Permission", Permissions.DeleteUsers));

    // Roles
    options.AddPolicy(Permissions.ViewRoles, policy =>
        policy.RequireClaim("Permission", Permissions.ViewRoles));
    options.AddPolicy(Permissions.CreateRoles, policy =>
        policy.RequireClaim("Permission", Permissions.CreateRoles));
    options.AddPolicy(Permissions.EditRoles, policy =>
        policy.RequireClaim("Permission", Permissions.EditRoles));
    options.AddPolicy(Permissions.DeleteRoles, policy =>
        policy.RequireClaim("Permission", Permissions.DeleteRoles));

    // Courses
    options.AddPolicy(Permissions.ViewCourses, policy =>
        policy.RequireClaim("Permission", Permissions.ViewCourses));
    options.AddPolicy(Permissions.CreateCourses, policy =>
        policy.RequireClaim("Permission", Permissions.CreateCourses));
    options.AddPolicy(Permissions.EditCourses, policy =>
        policy.RequireClaim("Permission", Permissions.EditCourses));
    options.AddPolicy(Permissions.DeleteCourses, policy =>
        policy.RequireClaim("Permission", Permissions.DeleteCourses));

    // Lessons
    options.AddPolicy(Permissions.ViewLessons, policy =>
        policy.RequireClaim("Permission", Permissions.ViewLessons));
    options.AddPolicy(Permissions.CreateLessons, policy =>
        policy.RequireClaim("Permission", Permissions.CreateLessons));
    options.AddPolicy(Permissions.EditLessons, policy =>
        policy.RequireClaim("Permission", Permissions.EditLessons));
    options.AddPolicy(Permissions.DeleteLessons, policy =>
        policy.RequireClaim("Permission", Permissions.DeleteLessons));

    // Enrollments
    options.AddPolicy(Permissions.ViewEnrollments, policy =>
        policy.RequireClaim("Permission", Permissions.ViewEnrollments));
    options.AddPolicy(Permissions.ManageEnrollments, policy =>
        policy.RequireClaim("Permission", Permissions.ManageEnrollments));

    // Payments
    options.AddPolicy(Permissions.ViewPayments, policy =>
        policy.RequireClaim("Permission", Permissions.ViewPayments));
    options.AddPolicy(Permissions.ManagePayments, policy =>
        policy.RequireClaim("Permission", Permissions.ManagePayments));

    // Logs
    options.AddPolicy(Permissions.ViewLogs, policy =>
        policy.RequireClaim("Permission", Permissions.ViewLogs));

    // System Permissions
    options.AddPolicy(Permissions.ViewPermissions, policy =>
        policy.RequireClaim("Permission", Permissions.ViewPermissions));
    options.AddPolicy(Permissions.ManagePermissions, policy =>
        policy.RequireClaim("Permission", Permissions.ManagePermissions));
});

//builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IUserRolesRepository, UserRolesRepository>();
builder.Services.AddScoped<IRolePermissionsRepository, RolePermissionRepository>();
builder.Services.AddScoped<IGetAllRolePermissions, GetAllRolePermissionsRepository>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConnSQL")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, // Tự kiểm tra Issuer
            ValidateAudience = true, // Tự kiểm tra Audience
            ValidateLifetime = true, // Tự kiểm tra thời gian hết hạn
            ValidateIssuerSigningKey = true, // Tự kiểm tra khóa bí mật

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy.WithOrigins("http://localhost:4200") // Angular chạy ở 4200
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();



app.MapControllers();

app.Run();
