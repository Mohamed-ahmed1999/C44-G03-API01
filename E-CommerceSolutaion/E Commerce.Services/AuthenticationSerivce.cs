using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Services.Abstraction;
using E_Commerce.Shared.CommonResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Services
{
    public class AuthenticationSerivce : IAuthenticationSerivce
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthenticationSerivce(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO)
        {
            var User = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (User is null)
            {
                return Error.InvalidCredentials("User.InvalidCredentials");
            }
            var IsPasswordValid = await _userManager.CheckPasswordAsync(User, loginDTO.Password);
            if (!IsPasswordValid)
            {
                return Error.InvalidCredentials("User.InvalidCredentials");
            }
            return new UserDTO(User.Email!, User.DisplayName, "Token");
        }

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
        {
            var User = new ApplicationUser
            {
                Email = registerDTO.Email,
                DisplayName = registerDTO.DisplayName,
                UserName = registerDTO.UserName,
                PhoneNumber = registerDTO.PhoneNumber
            };
            var IdentityResult = await _userManager.CreateAsync(User, registerDTO.Password);

            if (IdentityResult.Succeeded)
            {
                return new UserDTO(User.Email!, User.DisplayName, "Token");
            }
            return IdentityResult.Errors
                .Select(e => Error.Validation( e.Code,e.Description)).ToList();
        }
    }
}
