using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stone_web.Data;
using Stone_web.Models;
using System.Diagnostics;

namespace Stone_web.Controllers
{
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        [Route("/")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Home";

            var blogs = _context.Blogs
                .OrderByDescending(b => b.CreatedAt)
                .Take(3)
                .Select(blog => new Blog
                {
                    Id = blog.Id,
                    Title = blog.Title,
                    Content = blog.Content,
                    CreatedAt = blog.CreatedAt,
                    UpdatedAt = blog.UpdatedAt,
                    ImagePath = !string.IsNullOrEmpty(blog.ImagePath)
                        ? (blog.ImagePath.StartsWith("/") ? blog.ImagePath : $"/uploads/{blog.ImagePath}")
                        : "/img/default-blog.jpg"
                })
                .ToList();

            return View("Index", blogs);
        }


        [Route("about")]
        public IActionResult About()
        {
            ViewData["Title"] = "About Us";
            return View("About");
        }

        [Route("services")]
        public IActionResult Services()
        {
            ViewData["Title"] = "Our Services";
            return View("Service");
        }

        [Route("services/details")]
        public IActionResult Details()
        {
            ViewData["Title"] = "Service Details";
            return View("Service-details");
        }

        [Route("contact-us")]
        public IActionResult Contact()
        {
            ViewData["Title"] = "Contact Us";
            return View("Contact");
        }

        [Route("blog")]
        public IActionResult Blog(int page = 1)
        {
            ViewData["Title"] = "Blog";
            int pageSize = 9;
            var totalBlogs = _context.Blogs.Count();
            var blogs = _context.Blogs
                .OrderBy(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(blog => new Blog
                {
                    Id = blog.Id,
                    Title = blog.Title,
                    Content = blog.Content,
                    CreatedAt = blog.CreatedAt,
                    UpdatedAt = blog.UpdatedAt,
                    ImagePath = !string.IsNullOrEmpty(blog.ImagePath)
                        ? blog.ImagePath.StartsWith("/") ? blog.ImagePath : $"/uploads/{blog.ImagePath}"
                        : "/img/default-blog.jpg"
                })
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalBlogs / pageSize);

            return View("Blogs", blogs);
        }

        [Route("team")]
        public IActionResult Team()
        {
            ViewData["Title"] = "Our Team";
            return View("Team");
        }

        [Route("team/details")]
        public IActionResult TeamDetails()
        {
            ViewData["Title"] = "Team Details";
            return View("Team-details");
        }

        [Route("news")]
        public IActionResult News()
        {
            ViewData["Title"] = "News";
            return View("News");
        }

        [Route("blog/details/{id}")]
        public IActionResult Details(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(b => b.Id == id);
            if (blog == null)
            {
                return NotFound();
            }

            ViewData["Title"] = blog.Title;

            var recentBlogs = _context.Blogs
                .Where(b => b.Id != id)
                .OrderByDescending(b => b.CreatedAt)
                .Take(6)
                .Select(b => new Blog
                {
                    Id = b.Id,
                    Title = b.Title,
                    CreatedAt = b.CreatedAt,
                    ImagePath = !string.IsNullOrEmpty(b.ImagePath)
                        ? (b.ImagePath.StartsWith("/") || b.ImagePath.StartsWith("~/")
                            ? b.ImagePath
                            : $"/uploads/{b.ImagePath}")
                        : "/img/default-blog.jpg"
                })
                .ToList();

            var nextBlogs = _context.Blogs
                .Where(b => b.CreatedAt > blog.CreatedAt)
                .OrderBy(b => b.CreatedAt)
                .Take(2)
                .Select(b => new Blog
                {
                    Id = b.Id,
                    Title = b.Title,
                    CreatedAt = b.CreatedAt,
                    ImagePath = !string.IsNullOrEmpty(b.ImagePath)
                        ? (b.ImagePath.StartsWith("/") || b.ImagePath.StartsWith("~/")
                            ? b.ImagePath
                            : $"/uploads/{b.ImagePath}")
                        : "/img/default-blog.jpg"
                })
                .ToList();

            ViewBag.RecentBlogs = recentBlogs;
            ViewBag.NextBlogs = nextBlogs;

            return View("News-details", blog);
        }

        [Route("pricing")]
        public IActionResult Pricing()
        {
            ViewData["Title"] = "Pricing";
            return View("Pricing");
        }

        [Route("faq")]
        public IActionResult Faq()
        {
            ViewData["Title"] = "FAQ's";
            return View("Faq");
        }

        [Route("projects")]
        public IActionResult projects()
        {
            ViewData["Title"] = "Projects";
            return View("Project");
        }

        [Route("projects/details")]
        public IActionResult Project_details()
        {
            ViewData["Title"] = "Project Details";
            return View("Project-details");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
