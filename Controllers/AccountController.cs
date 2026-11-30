using Microsoft.AspNetCore.Mvc;

namespace Accounting.BackOffice.Controllers
{
    public class AccountController : Controller
    {
        // GET: AccountController
        public ActionResult Index()
        {
            return View();
        }

    }
}
