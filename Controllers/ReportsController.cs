using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace User_Registration_and_Authentication.Controllers
{
    [Authorize(Policy = "ViewReportsPolicy")]
    [Authorize(Policy = "ViewReportsPolicy")]
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            return Content("Reports Page");
        }
    }
}
