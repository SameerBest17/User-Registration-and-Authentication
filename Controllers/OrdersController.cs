using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Threading.Tasks;

[Authorize(Policy = "CanViewOrders")]
public class OrdersController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public OrdersController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        ViewBag.Roles = await _userManager.GetRolesAsync(user);

        ViewBag.Claims = User.Claims
            .Select(c => $"{c.Type}: {c.Value}")
            .ToList();

        return View();
    }
}