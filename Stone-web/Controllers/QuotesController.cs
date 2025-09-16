using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stone_web.Data;
using Stone_web.Models;

namespace Stone_web.Controllers
{
    [Route("admin/[controller]")]
    public class QuotesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public QuotesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Admin | Blogs";
            var blogs = _context.Blogs.ToList();
            return View("~/Views/Backend/Blogs.cshtml", blogs);
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(Blog blog, IFormFile? image)
        {
            if (ModelState.IsValid)
            {
                if (image != null && image.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        image.CopyTo(stream);
                    }

                    blog.ImagePath = "/uploads/" + fileName;
                }

                blog.CreatedAt = DateTime.Now;
                _context.Blogs.Add(blog);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("~/Views/Backend/Blogs.cshtml", blog);
        }

        [HttpPost]
        [Route("Delete")]
        public IActionResult Delete(int id)
        {
            var blog = _context.Blogs.Find(id);
            if (blog != null)
            {
                _context.Blogs.Remove(blog);
                _context.SaveChanges();
            }
            else
            {
                TempData["ErrorMessage"] = "Blog not found.";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("Edit/{id?}")]
        public IActionResult Edit(int? id)
        {
            ViewData["Title"] = "Admin | Edit Blog";
            if (id == null)
            {
                return NotFound();
            }

            var blog = _context.Blogs.Find(id);
            if (blog == null)
            {
                return NotFound();
            }

            return View("~/Views/Backend/EditQuote.cshtml", blog);
        }

        [HttpPost]
        [Route("Edit/{id}")]
        public IActionResult Edit(int id, Blog blog, IFormFile? Image)
        {
            if (ModelState.IsValid)
            {
                var existingBlog = _context.Blogs.FirstOrDefault(b => b.Id == id);
                if (existingBlog == null)
                {
                    return NotFound();
                }

                existingBlog.Title = blog.Title;
                existingBlog.Content = blog.Content;
                existingBlog.UpdatedAt = DateTime.Now;

                if (Image != null && Image.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Image.CopyTo(stream);
                    }

                    if (!string.IsNullOrEmpty(existingBlog.ImagePath))
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingBlog.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    existingBlog.ImagePath = "/uploads/" + fileName;
                }

                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View("~/Views/Backend/EditQuote.cshtml", blog);
        }

        [HttpGet]
        [Route("GetEditForm/{id}")]
        public async Task<IActionResult> GetEditForm(int id)
        {
            var blog = await _context.Blogs.FindAsync(id);
            if (blog == null)
            {
                return NotFound(new { message = "Blog not found" });
            }
            
            return PartialView("~/Views/Backend/Partials/_EditQuoteModal.cshtml", blog);
        }
        
        [HttpPost]
        [Route("EditAjax")]
        public async Task<IActionResult> EditAjax(Blog blog, IFormFile? Image)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Please fill all required fields" });
                }
                
                var existingBlog = await _context.Blogs.FindAsync(blog.Id);
                if (existingBlog == null)
                {
                    return Json(new { success = false, message = "Blog not found" });
                }

                existingBlog.Title = blog.Title;
                existingBlog.Content = blog.Content;
                existingBlog.UpdatedAt = DateTime.Now;

                if (Image != null && Image.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }

                    // Delete old image if exists
                    if (!string.IsNullOrEmpty(existingBlog.ImagePath))
                    {
                        var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingBlog.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    existingBlog.ImagePath = "/uploads/" + fileName;
                }

                await _context.SaveChangesAsync();
                
                return Json(new { success = true, message = "Blog updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while updating the blog: " + ex.Message });
            }
        }

        [HttpPost]
        [Route("GetBlogsData")]
        public IActionResult GetBlogsData()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            var query = _context.Blogs.AsQueryable();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(b =>
                    b.Title.Contains(searchValue) ||
                    b.Content.Contains(searchValue)
                );
            }

            var recordsTotal = _context.Blogs.Count();
            var recordsFiltered = query.Count();

            var data = query
                .OrderByDescending(b => b.CreatedAt)
                .Skip(start)
                .Take(length)
                .ToList()
                .Select((b, i) => new
                {
                    rowNumber = start + i + 1,
                    createdAt = b.CreatedAt.ToString("dd-MM-yyyy"),
                    title = b.Title,
                    content = b.Content,
                    image = !string.IsNullOrEmpty(b.ImagePath)
                        ? $"<img src='{b.ImagePath}' alt='Blog Image' style='width: 100px; height: auto;' />"
                        : "",
                    actions = $@"
                            <button type='button' class='btn btn-sm btn-outline-primary me-1' onclick='openEditModal({b.Id})' title='Edit Blog'>
                                <i class='fas fa-edit'></i>
                            </button>
                            <button type='button' class='btn btn-sm btn-outline-danger' onclick='showDeleteConfirm({b.Id})' title='Delete Blog'>
                                <i class='fas fa-trash-alt'></i>
                            </button>
                            <form id='deleteBlogForm_{b.Id}' action='/admin/Quotes/Delete' method='post' style='display:none;'>
                                <input type='hidden' name='id' value='{b.Id}' />
                            </form>"
                        });

            return Json(new
            {
                draw = draw,
                recordsTotal = recordsTotal,
                recordsFiltered = recordsFiltered,
                data = data
            });
        }
    }
}