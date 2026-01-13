using Microsoft.AspNetCore.Identity;
using OgretmenPerformansTakip.Data;

namespace OgretmenPerformansTakip.Components.Account
{
    internal sealed class IdentityUserAccessor(UserManager<IdentityUser> userManager, IdentityRedirectManager redirectManager)
    {
        public async Task<IdentityUser> GetRequiredUserAsync(HttpContext context)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                redirectManager.RedirectToWithStatus("Account/Login", "Error: Unable to load user with ID '" + userManager.GetUserId(context.User) + "'.", context);
            }

            return user;
        }
    }
}