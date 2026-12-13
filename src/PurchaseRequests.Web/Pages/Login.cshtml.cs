using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PurchaseRequests.Web.Pages;

public sealed class LoginModel(SignInManager<IdentityUser> signIn) : PageModel
{
    public async Task<IActionResult> OnPostAsync(string? email, string? password)
    {
        if (User.Identity?.IsAuthenticated == true) return BadRequest();
        var result = await LocalIdentity.PasswordLogin(new(email, password), signIn);
        if (result.Succeeded) return RedirectToPage("/Login");
        ModelState.AddModelError("", "Sign-in failed. Check the disposable fixture account or wait if it is locked out.");
        Response.StatusCode = 401;
        return Page();
    }

    public async Task<IActionResult> OnPostLogoutAsync()
    {
        await signIn.SignOutAsync();
        return RedirectToPage("/Login");
    }
}
