using AuthenticatServer.Context;
using AuthenticatServer.Helpers;
using AuthenticatServer.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticatServer.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JWT _jwt;
        private readonly ILogger<AuthService> _logger;


        public AuthService(
            ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IWebHostEnvironment env,
            RoleManager<IdentityRole> roleManager,
            IOptions<JWT> jwt,
            ILogger<AuthService> logger)

        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _env = env;
            _roleManager = roleManager;
            _jwt = jwt.Value;
            _logger = logger;
        }







        public async Task<AuthModel> RegisterAsyncForInstitution(RegisterModelInstitution register)
        {
            try
            {
                _logger.LogInformation("Starting registration process for institution.");

                // Check if email is already registered
                if (await _userManager.FindByEmailAsync(register.Email) != null)
                {
                    _logger.LogWarning($"Email '{register.Email}' is already registered.");
                    return new AuthModel { Message = "Email already registered" };
                }

                // Check if username is already registered
                if (await _userManager.FindByNameAsync(register.UserName) != null)
                {
                    _logger.LogWarning($"Username '{register.UserName}' is already registered.");
                    return new AuthModel { Message = "Username already registered" };
                }

                var user = new ApplicationUser
                {
                    UserName = register.UserName,
                    Email = register.Email,
                    IsEnable = false,
                    Institution = new Institution
                    {
                        Name = register.Name,
                    }
                };
                user.Institution.Id = user.Id;

                var result = await _userManager.CreateAsync(user, register.Password);

                if (!result.Succeeded)
                {
                    _logger.LogError("Failed to create user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    return new AuthModel { Message = "Registration failed" };
                }

                // Assign the role "Institution" to the user
                await _userManager.AddToRoleAsync(user, "Institution");

                var jwtSecurityToken = await CreateJwtToken(user);
                return new AuthModel
                {
                    UserId=user.Id,
                    Email = user.Email,
                    ExpiresOn = jwtSecurityToken.ValidTo,
                    IsAuthenticated = true,
                    Role = "Institution",
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    Username = user.UserName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during institution registration.");
                return new AuthModel { Message = "An error occurred during registration. Please try again." };
            }
        }

        public async Task<AuthModel> RegisterAsyncForUser(RegisterModelNormalUser register)
        {
            try
            {
                _logger.LogInformation("Starting registration process for normal user.");

                // Check if email is already registered
                if (await _userManager.FindByEmailAsync(register.Email) != null)
                {
                    _logger.LogWarning($"Email '{register.Email}' is already registered.");
                    return new AuthModel { Message = "Email already registered" };
                }

                // Check if username is already registered
                if (await _userManager.FindByNameAsync(register.UserName) != null)
                {
                    _logger.LogWarning($"Username '{register.UserName}' is already registered.");
                    return new AuthModel { Message = "Username already registered" };
                }

                var user = new ApplicationUser
                {
                    UserName = register.UserName,
                    Email = register.Email,
                    IsEnable = true,
                    NormalUser = new NormalUser
                    {
                        FirstName = register.FirstName,
                        LastName = register.LastName,
                    }
                };

                if (register.Image != null)
                {
                    // Ensure the directory exists
                    var imagesPath = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(imagesPath))
                    {
                        Directory.CreateDirectory(imagesPath);
                    }

                    // Generate a unique filename for the image
                    var imagePath = Path.Combine(imagesPath, Guid.NewGuid().ToString() + Path.GetExtension(register.Image.FileName));

                    // Save the image file to server
                    using (var stream = new FileStream(imagePath, FileMode.Create))
                    {
                        await register.Image.CopyToAsync(stream);
                    }
                    user.NormalUser.Id = user.Id;
                    user.NormalUser.Image = register.Image;

                    user.NormalUser.ImagePath = imagePath;
                }

                var result = await _userManager.CreateAsync(user, register.Password);

                if (!result.Succeeded)
                {
                    _logger.LogError("Failed to create user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    return new AuthModel { Message = "Registration failed" };
                }

                await _userManager.AddToRoleAsync(user, "User");

                var jwtSecurityToken = await CreateJwtToken(user);

                return new AuthModel
                {
                    UserId = user.Id,
                    Email = user.Email,
                    ExpiresOn = jwtSecurityToken.ValidTo,
                    IsAuthenticated = true,
                    Role = "User",
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    Username = user.UserName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during normal user registration.");
                return new AuthModel { Message = "An error occurred during registration. Please try again." };
            }
        }

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            try
            {


                //

                _logger.LogInformation("Creating JWT token for user {UserName}.", user.UserName);

                var userClaims = await _userManager.GetClaimsAsync(user);
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? string.Empty;
                                var roleClaim = new Claim(ClaimTypes.Role, roles.FirstOrDefault());

                var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim("uid", user.Id)
                };

                if (role.ToLower() == "user")
                {
                    claims.Add(new Claim("FirstName", user.NormalUser.FirstName));
                    claims.Add(new Claim("LastName", user.NormalUser.LastName));
                }

                claims.AddRange(userClaims);
                claims.Add(roleClaim);

                var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
                var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

                var jwtSecurityToken = new JwtSecurityToken(
                    issuer: _jwt.Issuer,
                    audience: _jwt.Audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(_jwt.DurationInDays),
                    signingCredentials: signingCredentials);

                return jwtSecurityToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating JWT token.");
                throw;
            }
        }

        public async Task<AuthModel> LoginAsync(LoginModel login)
        {
            var authModel = new AuthModel();

            var user = await _userManager.FindByNameAsync(login.UserName);

            if (user == null || !await _userManager.CheckPasswordAsync(user, login.Password))
            {
                authModel.Message = "Email or Password is incorrect";
                return authModel;
            }
            var normUser = await _context.NormalUsers.FindAsync(user.Id);

            if (normUser is not null)
            {
                user.NormalUser= normUser;
            }

                if (user.IsEnable == false)
            {
                authModel.Message = "The account has not been activated yet";
                return authModel;
            }

            var jwtSecurityToken = await CreateJwtToken(user);
            var roles = await _userManager.GetRolesAsync(user);

            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.ExpiresOn = jwtSecurityToken.ValidTo;
            authModel.Role = roles.FirstOrDefault();

            return authModel;




        }

        
    public async Task<bool> LogoutAsync(string userId)
            {
                // Optional: Log the logout event
                _logger.LogInformation("User {UserId} is logging out.", userId);

                // Since JWT tokens are stateless, you cannot invalidate them server-side.
                // You can optionally implement a blacklist or other mechanism to track invalidated tokens.

                // For now, return true to indicate successful logout handling.
                return await Task.FromResult(true);
            }



        public async Task<bool> ActivationAccount(string id)
        {
           

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return false;
            }
            user.IsEnable = true;
            
            return true;
        }

    }

}
