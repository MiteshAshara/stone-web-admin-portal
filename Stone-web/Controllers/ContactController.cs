using Microsoft.AspNetCore.Mvc;
using Stone_web.Data;
using Stone_web.Models;

namespace Stone_web.Controllers
{
    [Route("admin/[controller]")]
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Admin | Contacts";
            var messages = _context.ContactMessages.ToList();
            return View("~/Views/Backend/Contacts.cshtml", messages);
        }

        [HttpPost]
        public IActionResult SubmitContact(ContactMessage contactMessage)
        {
            if (ModelState.IsValid)
            {
                contactMessage.CreatedAt = DateTime.Now;
                _context.ContactMessages.Add(contactMessage);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Your message has been sent successfully!";
                return RedirectToAction("Contact", "Home");
            }

            TempData["ErrorMessage"] = "Please fix the errors in the form.";
            return RedirectToAction("Contact", "Home");
        }
        [HttpPost]
        [Route("Delete")]
        public IActionResult Delete(int id)
        {
            var message = _context.ContactMessages.Find(id);
            if (message != null)
            {
                _context.ContactMessages.Remove(message);
                _context.SaveChanges();
            }
            else
            {
                TempData["ErrorMessage"] = "Message not found.";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("GetContactsData")]
        public IActionResult GetContactsData()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Convert.ToInt32(Request.Form["start"].FirstOrDefault() ?? "0");
            var length = Convert.ToInt32(Request.Form["length"].FirstOrDefault() ?? "10");
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            var query = _context.ContactMessages.AsQueryable();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(m =>
                    m.FirstName.Contains(searchValue) ||
                    m.LastName.Contains(searchValue) ||
                    m.Email.Contains(searchValue) ||
                    m.PhoneNumber.Contains(searchValue) ||
                    m.Message.Contains(searchValue)
                );
            }

            var recordsTotal = _context.ContactMessages.Count();
            var recordsFiltered = query.Count();

            var data = query
                .OrderByDescending(m => m.CreatedAt)
                .Skip(start)
                .Take(length)
                .ToList()
                .Select((m, i) => new
                {
                    rowNumber = start + i + 1,
                    createdAt = m.CreatedAt.ToString("MMM dd, yyyy"),
                    firstName = m.FirstName,
                    lastName = m.LastName,
                    email = m.Email,
                    phoneNumber = m.PhoneNumber,
                    message = m.Message,
                    actions = $@"
                                <div class='text-end pe-3'>
                                    <button type='button' class='btn btn-sm btn-primary view-message' data-id='{m.Id}'>
                                        <i class='fas fa-eye me-1'></i>
                                    </button>
                                    <button type='button' class='btn btn-sm btn-danger' onclick='showContactDeleteConfirm({m.Id})'>
                                        <i class='fas fa-trash-alt me-1'></i>
                                    </button>
                                    <form id='deleteContactForm_{m.Id}' action='/admin/Contact/Delete' method='post' style='display:none;'>
                                        <input type='hidden' name='id' value='{m.Id}' />
                                    </form>
                                </div>"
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