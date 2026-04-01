//using Microsoft.AspNetCore.Mvc;
//using Password.DTOs;
//using Password.Services.Interfaces;

//namespace Password.Controllers
//{
//    public class AuthController : Controller
//    {
//        readonly IAuthService _authService;

//        public AuthController(IAuthService authService)
//        {
//            _authService = authService;
//        }

//        [HttpGet]
//        public IActionResult Register()
//        {
//            return View();
//        }
//        [HttpPost]
//        public IActionResult Register(RegisterDto obj)
//        {
//            if(!ModelState.IsValid)
//            {
//                return View(obj);
//            }

//            _authService.Register(obj);
//            return RedirectToAction("Users");
//        }
//        [HttpGet]
//        public IActionResult Login()
//        {
//            return View();
//        }

//        [HttpPost] 
//        public IActionResult Login(LoginDto obj)
//        {
//            if (!ModelState.IsValid)
//            {
//                return View(obj);
//            }

//            var user = _authService.Login(obj);

//            if (user == null)
//            {
//                ModelState.AddModelError(string.Empty, "Невірний Email або пароль");
//                return View(obj);
//            }

//            return RedirectToAction("Users");
//        }

//        [HttpGet]
//        public IActionResult Users()
//        {
//            var users = _authService.GetAllUsers();
//            return View(users);
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}

using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Password.DTOs;
using System.Security.Claims;
using System.Text;


namespace Password.Controllers
{
    [ApiController]
    public class AuthController : ControllerBase
    {
        readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost]
        public IActionResult Login([FromBody] LoginDto request)
        {
            if (request.Email != "qwe@gmail.com" && request.Password != "qweqwe")
            {
                return Unauthorized("Wrong login or password");
            }
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, request.Email),
                new Claim(ClaimTypes.Role, "Admin")
            };
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));

            return Ok(pass);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("Ok");
        }
    }
}