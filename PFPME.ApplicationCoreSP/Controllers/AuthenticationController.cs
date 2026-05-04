//using Microsoft.AspNetCore.Mvc;
//using PFPME.Models.Envoyer;
//using PFPME.ServicesCore.Interfaces.Auth;

//namespace PFPME.ApplicationCoreSP.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthenticationController : ControllerBase
//    {
//        private readonly IAuthenticationService _authService;

//        public AuthenticationController(IAuthenticationService authService)
//        {
//            _authService = authService;
//        }

//        [HttpPost("login")]
//        public async Task<IActionResult> Login([FromBody] AuthenticationModel model)
//        {
//            var result = await _authService.Login(model);
//            return Ok(result);
//        }

//        [HttpPost("refresh-token")]
//        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
//        {
//            var result = await _authService.RefreshToken(refreshToken);
//            return Ok(result);
//        }

//        [HttpPost("logout")]
//        public async Task<IActionResult> Logout([FromBody] string userName)
//        {
//            var result = await _authService.Logout(userName);
//            return Ok(result);
//        }

//        [HttpPost("revoke")]
//        public async Task<IActionResult> RevokeToken([FromBody] string userName)
//        {
//            var result = await _authService.RevokeToken(userName);
//            return Ok(result);
//        }
//    }
//} 