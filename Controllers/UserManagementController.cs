using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class UserManagementController : Controller
{
    [Authorize(Policy = "CreateUserPolicy")]
    public IActionResult Create()
    {
        return Content("Create User");
    }

    [Authorize(Policy = "EditUserPolicy")]
    public IActionResult Edit()
    {
        return Content("Edit User");
    }

    [Authorize(Policy = "DeleteUserPolicy")]
    public IActionResult Delete()
    {
        return Content("Delete User");
    }
}