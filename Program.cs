using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using User_Registration_and_Authentication.Constants;

var builder = WebApplication.CreateBuilder(args);

// MVC + Razor
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// DB Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=auth.db"));

// Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Authorization Policies (Claims-based)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CreateUserPolicy",
        policy => policy.RequireClaim("Permission", Permissions.CreateUser));

    options.AddPolicy("EditUserPolicy",
        policy => policy.RequireClaim("Permission", Permissions.EditUser));

    options.AddPolicy("DeleteUserPolicy",
        policy => policy.RequireClaim("Permission", Permissions.DeleteUser));

    options.AddPolicy("ViewReportsPolicy",
        policy => policy.RequireClaim("Permission", Permissions.ViewReports));

    options.AddPolicy("ApproveOrdersPolicy",
        policy => policy.RequireClaim("Permission", Permissions.ApproveOrders));
    // Add this line to define the missing policy
    options.AddPolicy("CanViewOrders",
        policy => policy.RequireClaim("Permission", "CanViewOrders"));
});

var app = builder.Build();

// Error handling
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

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.MapRazorPages();


// SEED DATABASE (CORRECT PLACE)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    await SeedData.SeedAsync(userManager, roleManager);
}

app.Run();