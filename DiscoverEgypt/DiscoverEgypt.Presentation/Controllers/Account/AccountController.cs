using DiscoverEgypt.Application.Features.Accounts.Requests;
using DiscoverEgypt.Presentation.ViewModels.Account;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authentication;

namespace DiscoverEgypt.Presentation.Controllers.Account
{
    public sealed class AccountController : Controller
    {
        private readonly IMediator _mediator;

        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mediator.Send(new LoginAccountCommand(model.Email, model.Password, model.RememberMe), cancellationToken);
                if (!result.Succeeded)
                {
                    AddErrors(result.Errors);
                    return View(model);
                }

                if (!string.IsNullOrWhiteSpace(model.ReturnUrl)
                    && Url.IsLocalUrl(model.ReturnUrl)
                    && CanAccessRoleSpecificReturnUrl(model.ReturnUrl, result))
                    return Redirect(model.ReturnUrl);

                if (result.IsHost) return Redirect("/Host/Experiences");
                if (result.IsTourist) return RedirectToAction("Index", "TouristDashboard");
                if (result.IsAdmin) return Redirect("/Admin/Monitoring");
                return RedirectToAction(nameof(Welcome));
            }
            catch (FluentValidation.ValidationException exception)
            {
                AddErrors(exception.Errors.Select(error => error.ErrorMessage));
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _mediator.Send(new RegisterAccountCommand(
                    model.FullName,
                    model.Email,
                    model.Password,
                    model.ConfirmPassword,
                    model.Role,
                    model.AcceptTerms), cancellationToken);
                if (!result.Succeeded)
                {
                    AddErrors(result.Errors);
                    return View(model);
                }

                return RedirectToAction(nameof(Welcome));
            }
            catch (FluentValidation.ValidationException exception)
            {
                AddErrors(exception.Errors.Select(error => error.ErrorMessage));
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        [HttpGet]
        public IActionResult Welcome() => User.Identity?.IsAuthenticated == true ? View() : Challenge();

        private void AddErrors(IEnumerable<string> errors)
        {
            foreach (var error in errors) ModelState.AddModelError(string.Empty, error);
        }

        private static bool CanAccessRoleSpecificReturnUrl(
            string returnUrl,
            DiscoverEgypt.Application.Responses.Accounts.AccountAuthenticationResponse account)
        {
            if (TargetsAnyRoute(returnUrl, "Admin")) return account.IsAdmin;
            if (TargetsAnyRoute(returnUrl, "Host", "Bookings", "Dashboard", "Earnings", "Profile"))
                return account.IsHost;
            if (TargetsAnyRoute(returnUrl,
                "Tourist", "TouristDashboard", "TouristBookings", "TouristDisputes",
                "TouristPreferences", "TouristReviews", "TouristNotifications",
                "ExperienceBookings", "GuideBookings", "MockPayments", "Recommendations"))
                return account.IsTourist;

            return true;
        }

        private static bool TargetsAnyRoute(string returnUrl, params string[] routeRoots)
        {
            var path = returnUrl.Split('?', '#')[0];
            return routeRoots.Any(routeRoot =>
                path.Equals($"/{routeRoot}", StringComparison.OrdinalIgnoreCase)
                || path.StartsWith($"/{routeRoot}/", StringComparison.OrdinalIgnoreCase));
        }
    }
}

