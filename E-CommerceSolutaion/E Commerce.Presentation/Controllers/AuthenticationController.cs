using E_Commerce.Services.Abstraction;
using E_Commerce.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Mvc;


namespace E_Commerce.Presentation.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationSerivce _authenticationService;

        public AuthenticationController(IAuthenticationSerivce authenticationSerivce)
        {
            _authenticationService = authenticationSerivce;
        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
            var userDTO = await _authenticationService.LoginAsync(loginDTO);
            return HandleResult(userDTO);
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
        {
            var userDTO = await _authenticationService.RegisterAsync(registerDTO);
            return HandleResult(userDTO);
        }

    }
}
