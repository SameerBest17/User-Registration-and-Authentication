using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using User_Registration_and_Authentication.Constants;

public static class SeedData
{

    public static async Task SeedAsync(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        string[] roles =
        {
            "Admin",
            "Manager",
            "Employee"
        };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role));
            }
        }

        await CreateAdmin(userManager);
        await CreateManager(userManager);
        await CreateEmployee(userManager);
    }

    private static async Task CreateAdmin(
        UserManager<IdentityUser> userManager)
    {
        string email = "admin@test.com";

        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
            return;

        user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        await userManager.CreateAsync(
            user,
            "Admin@123");

        await userManager.AddToRoleAsync(user, "Admin");
        var adminClaims = new[]
                    {
                Permissions.CreateUser,
                Permissions.EditUser,
                Permissions.DeleteUser,
                Permissions.ViewReports,
                Permissions.ApproveOrders
            };

        foreach (var permission in adminClaims)
        {
            await AddClaimIfNotExists(userManager, user,
                new Claim("Permission", permission));
        }
    }

    private static async Task CreateManager(
        UserManager<IdentityUser> userManager)
    {
        string email = "manager@test.com";

        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
            return;

        user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        await userManager.CreateAsync(
            user,
            "Manager@123");

        await userManager.AddToRoleAsync(user, "Manager");

        await AddClaimIfNotExists(userManager, user,
            new Claim("Permission", Permissions.ViewReports));

        await AddClaimIfNotExists(userManager, user,
            new Claim("Permission", Permissions.ApproveOrders));
    }

    private static async Task CreateEmployee(
        UserManager<IdentityUser> userManager)
    {
        string email = "employee@test.com";

        var user = await userManager.FindByEmailAsync(email);

        if (user != null)
            return;

        user = new IdentityUser
        {
            UserName = email,
            Email = email
        };

        await userManager.CreateAsync(
            user,
            "Employee@123");

        await userManager.AddToRoleAsync(user, "Employee");

        await AddClaimIfNotExists(userManager, user,
            new Claim("Permission", Permissions.ViewReports));
    }
    private static async Task AddClaimIfNotExists(
        UserManager<IdentityUser> userManager,
        IdentityUser user,
        Claim claim)
    {
        var existingClaims = await userManager.GetClaimsAsync(user);

        if (!existingClaims.Any(c => c.Type == claim.Type && c.Value == claim.Value))
        {
            // FIX: Use the actual Identity method to add the claim
            await userManager.AddClaimAsync(user, claim);
        }
    }
}