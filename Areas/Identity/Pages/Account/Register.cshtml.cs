using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Accounting.BackOffice.Areas.Identity.Pages.Account;

// Override the packaged UI endpoint so registration stays disabled.
[AllowAnonymous]
[IgnoreAntiforgeryToken]
public class RegisterModel : PageModel
{
    public IActionResult OnGet() => NotFound();
    public IActionResult OnPost() => NotFound();
}
