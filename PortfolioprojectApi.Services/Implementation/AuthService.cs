using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using PortfolioProject.core.Interfaces;
using PortfolioProject.core.Responses;
using PortfolioprojectApi.core.Abstract;

namespace PortfolioprojectApi.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IEmailServices _emailServices;
        private readonly string _frontendDomain;

        public AuthService(UserManager<IdentityUser> userManager,
                           SignInManager<IdentityUser> signInManager,
                           ITokenService tokenService,
                           IEmailServices emailServices,
                           IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _emailServices = emailServices;
            _frontendDomain = configuration["Frontend:Domain"];
        }
        #region RegisterAsync
        public async Task<ApiResponse<string>> RegisterAsync(string username, string email, string password)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
                return ApiResponse<string>.Failure("Email is already registered.");

            var user = new IdentityUser
            {
                UserName = username,
                Email = email
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return ApiResponse<string>.Failure(result.Errors.Select(e => e.Description));

            // توليد Token لتأكيد الايميل
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            // نجيب الـ frontend URL من الـ appsettings
            var confirmationLink = $"{_frontendDomain}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";

            // إرسال رسالة التأكيد
            await _emailServices.SendEmailAsync(user.Email, "Confirm your email",
                $"Hello {user.UserName},<br/>Please confirm your account by clicking <a href='{confirmationLink}'>here</a>.");

            return ApiResponse<string>.Success("Registration successful. Please confirm your email.");
        }
        #endregion

        #region LoginAsync
        public async Task<ApiResponse<string>> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return ApiResponse<string>.Failure("Invalid credentials");

            if (!user.EmailConfirmed)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var confirmationLink = $"{_frontendDomain}/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";
                await _emailServices.SendEmailAsync(user.Email, "Confirm your email",
                    $"Click here to confirm your account: <a href='{confirmationLink}'>Confirm Email</a>");

                return ApiResponse<string>.Failure("Email not verified. Confirmation email has been sent.");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, false);
            if (!result.Succeeded)
                return ApiResponse<string>.Failure("Invalid credentials");

            var tokenString = await _tokenService.CreateTokenAsync(user);
            return ApiResponse<string>.Success(tokenString, "Login successful");
        }

        #endregion

        #region ConfirmEmailAsync
        public async Task<ApiResponse<string>> ConfirmEmailAsync(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<string>.Failure("Verification failed: User not found.");

            var decodedToken = Uri.UnescapeDataString(token);
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return ApiResponse<string>.Failure($"Email verification failed: {string.Join(", ", errors)}");
            }

            var jwtToken = await _tokenService.CreateTokenAsync(user);

            return ApiResponse<string>.Success(jwtToken, "Email confirmed successfully. You are now authenticated.");
        }
        #endregion

    }
}
