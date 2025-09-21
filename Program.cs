using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Business.Services;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Data.Seeders;
using EventTicketingWebApp.Middleware;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Repository;
using EventTicketingWebApp.Repository.Interface;
using EventTicketingWebApp.Repository.Service;
using EventTicketingWebApp.Seeders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Add custom services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<DataSeedingService>();
builder.Services.AddScoped<EmailHelper>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Add PayHere Helper as Singleton
builder.Services.AddSingleton<PayHereHelper>(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var logger = provider.GetRequiredService<ILogger<PayHereHelper>>();
    var helper = PayHereHelper.Instance;
    helper.Initialize(configuration, logger);
    return helper;
});



builder.Services.AddScoped<ICustomerService, CustomerService>();
// Add session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

// Repository and Service registrations
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IPromoCodeService, PromoCodeService>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IOrganizerService, OrganizerService>();
builder.Services.AddScoped<EventSeeder>();
builder.Services.AddScoped<DataSeeder>();



var app = builder.Build();

// Seed admin user and sample data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedAdminUser(services);
    
    // Seed sample data
    var dataSeedingService = services.GetRequiredService<DataSeedingService>();
    await dataSeedingService.SeedDataAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add session middleware
app.UseSession();

// Add custom authentication middleware
app.UseCustomAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

app.Run();

// Method to seed admin user
static async Task SeedAdminUser(IServiceProvider serviceProvider)
{
    var authService = serviceProvider.GetRequiredService<IAuthService>();
    var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

    // Create admin user if it doesn't exist
    var adminEmail = "admin@eventticketing.com";
    var adminUser = await authService.GetUserByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        var adminModel = new RegisterViewModel
        {
            Email = adminEmail,
            Password = "Admin123!",
            ConfirmPassword = "Admin123!",
            FirstName = "System",
            LastName = "Administrator",
            Role = EventTicketingWebApp.Helpers.UserRole.Admin
        };

        await authService.RegisterAsync(adminModel);
    }
}
