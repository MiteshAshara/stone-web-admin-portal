using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stone_web.Data;
using Stone_web.Models;
using Stone_web.Services;
using System.Security.Claims;

namespace Stone_web.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;
        private readonly IAdminService _adminService;

        public AdminController(ApplicationDbContext context, IJwtService jwtService, IAdminService adminService)
        {
            _context = context;
            _jwtService = jwtService;
            _adminService = adminService;
        }
        private bool IsLoggedIn()
        {
            return HttpContext.User.Identity?.IsAuthenticated == true && 
                   HttpContext.User.IsInRole("Admin");
        }
        
        private int GetCurrentAdminId()
        {
            var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out int userId) ? userId : 0;
        }

        [HttpGet("/admin")]
        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                ViewData["Title"] = "Admin | Login";
                return RedirectToAction("Login");
            }

            ViewData["Title"] = "Admin | Login";
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (IsLoggedIn())
            {
                ViewData["Title"] = "Admin | Login";
                return RedirectToAction("Dashboard");
            }

            ViewData["Title"] = "Admin | Login";
            return View("~/Views/Backend/Login.cshtml");
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Error"] = "Please provide both username and password";
                return View("~/Views/Backend/Login.cshtml");
            }

            var admin = await _adminService.AuthenticateAsync(request.Username, request.Password);
            if (admin == null)
            {
                ViewData["Error"] = "Invalid username or password";
                return View("~/Views/Backend/Login.cshtml");
            }

            var token = _jwtService.GenerateToken(admin);
            var expires = DateTime.UtcNow.AddHours(1);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = expires
            };
            Response.Cookies.Append("AdminToken", token, cookieOptions);

            return RedirectToAction("Dashboard");
        }
        
        [HttpPost("admin/api/login")]
        public async Task<IActionResult> ApiLogin([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { message = "Please provide both username and password" });
            }

            var admin = await _adminService.AuthenticateAsync(request.Username, request.Password);
            if (admin == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            var token = _jwtService.GenerateToken(admin);
            var expires = DateTime.UtcNow.AddHours(1);

            var response = new LoginResponse
            {
                Token = token,
                Expires = expires,
                Role = admin.Role,
                Username = admin.Username
            };

            return Ok(response);
        }

        [HttpGet("/admin/dashboard")]
        public IActionResult Dashboard()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login");
            }

            var totalContacts = _context.ContactMessages.Count();
            var todayContacts = _context.ContactMessages.Count(c => c.CreatedAt.Date == DateTime.Today);
            var thisMonthContacts = _context.ContactMessages.Count(c =>
                c.CreatedAt.Month == DateTime.Now.Month && c.CreatedAt.Year == DateTime.Now.Year);
            var totalBlogs = _context.Blogs.Count();

            ViewBag.TotalContacts = totalContacts;
            ViewBag.TodayContacts = todayContacts;
            ViewBag.ThisMonthContacts = thisMonthContacts;
            ViewBag.TotalBlogs = totalBlogs;

            ViewData["Title"] = "Admin | Dashboard";
            return View("~/Views/Backend/Dashboard.cshtml");
        }

        [HttpGet("/admin/manage-quotes")]
        public IActionResult Quotes()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login");
            }

            ViewData["Title"] = "Admin | Blogs";
            return View("~/Views/Backend/Quotes.cshtml");
        }

        [HttpGet("/admin/logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("AdminToken");
            
            HttpContext.Session.Clear();

            foreach (var cookie in Request.Cookies.Keys)
            {
                Response.Cookies.Delete(cookie);
            }

            return RedirectToAction("Login");
        }

        [HttpGet("/admin/contact-message/{id}")]
        public IActionResult GetContactMessageDetails(int id)
        {
            var message = _context.ContactMessages.FirstOrDefault(c => c.Id == id);
            if (message == null)
            {
                return NotFound();
            }
            return PartialView("~/Views/Backend/Partials/_ContactMessageDetails.cshtml", message);
        }

    }
}