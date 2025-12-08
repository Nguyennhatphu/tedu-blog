using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TeduBlog.Core.Domaind.Identity;
using TeduBlog.Data;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var connectionString = configuration.GetConnectionString("DefaultConnection");

//Config DB Context and ASP.NET Core Identity
builder.Services.AddDbContext<TeduBlogContext>(options =>
                options.UseSqlServer(connectionString));

builder.Services.AddIdentity<AppUser, AppRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<TeduBlogContext>();

builder.Services.Configure<IdentityOptions>(options =>
{
    // Password settings. (Thiết lập Mật Khẩu)
    options.Password.RequireDigit = true; // Password cần số không
    options.Password.RequireLowercase = true;// Cần chữ thường không
    options.Password.RequireNonAlphanumeric = true;// Cần ký tự đặc biệt không
    options.Password.RequireUppercase = true;// Cần chữ hoa hay không
    options.Password.RequiredLength = 6;// Độ dài tối thiểu bao nhiêu
    options.Password.RequiredUniqueChars = 1;// Unit char bao nhiêu

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);// Thời gian logout bao lâu
    options.Lockout.MaxFailedAccessAttempts = 5;// Log sai bao nhiều lần là khoá
    options.Lockout.AllowedForNewUsers = true; // Log new user không

    // User settings.
    options.User.AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = false;
});

// Add services to the container.

// Default config for ASP.NET Core
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
