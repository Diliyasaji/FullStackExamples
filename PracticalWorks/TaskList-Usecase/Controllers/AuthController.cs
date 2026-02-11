using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TaskList_Usecase.Interfaces;
using TaskList_Usecase.Request;

namespace TaskList_Usecase.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUpAsync([FromBody] SignUpRequest signUp)
        {
            var result = await authService.SignUpAsync(signUp);
            if (result == null)
            {
                return BadRequest();
            }
            return Ok(result);
        }

        [HttpPost("SignIn")]
        public async Task<IActionResult> SignInAsync(SignInRequest signIn)
        {
            var result = await authService.SignInAsync(signIn);
            if (result == null)
            {
                return BadRequest();
            }
            return Ok(result);
        }
    }
}
