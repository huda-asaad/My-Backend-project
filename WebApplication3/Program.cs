using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication3.Data;
using WebApplication3.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("server=.;database=Productes;integrated security=true;trust server certificate=true")
);

/* 1 = here Constructor Injection
 * 2 = http يتم انشاء نسخه واحد لكل  service lifetimes
 * 3 = استخدمت scoped كل مستخدم سيحصل على كائن خاص به وحده 
 */
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// JWT Authentication
// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            // استخدام ?? لضمان وجود قيمة نصية ومنع تحذير الـ Null
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "WebApplication3",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "WebApplication3Users",
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "A_Very_Long_Default_Secret_Key_For_Safety_123456")
            )
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

