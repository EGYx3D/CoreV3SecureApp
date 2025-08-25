using CoreV3SecureApp.Data;
using CoreV3SecureApp.Models;
using CoreV3SecureApp.Services;
using CoreV3SecureApp.Services.Mediator;
using CoreV3SecureApp.Services.Password;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Configure EF Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity configuration
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Register services
builder.Services.AddScoped<IPasswordStrategy, SimplePasswordStrategy>();
builder.Services.AddScoped<IMediator, Mediator>();

//SMTP builder
builder.Services.AddSingleton(new EmailSender(
    smtpHost: "smtp.gmail.com",
    smtpPort: 587,
    smtpUser: "rhassan0615@gmail.com",
    smtpPass: "lafp mesi fufw erfk",
    enableSsl: true
));

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
