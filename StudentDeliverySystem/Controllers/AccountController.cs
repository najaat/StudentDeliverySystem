using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentDeliverySystem.Data;
using StudentDeliverySystem.Models;
using System.Linq;

namespace WebApplication_DeliverySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                var exist = _context.Users.Any(u => u.Username == user.Username);
                if (exist)
                {
                    ModelState.AddModelError("Username", "This User Name is Already Exist");
                    return View(user);
                }
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(user);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);
                return RedirectToAction("DeliveryRequest");
            }
            ModelState.AddModelError(string.Empty, "Username or Password Not Correct");
            return View();
        }

        [HttpGet]
        public IActionResult DeliveryRequest()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null)
            {
                return RedirectToAction("Login");
            }

            var requests = _context.DeliveryRequests.Where(r => r.UserId == currentUserId).ToList();
            return View(requests);
        }
        [HttpPost]
        public IActionResult Create(DeliveryRequest request)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null)
            {
                return RedirectToAction("Login");
            }
            if (ModelState.IsValid)
            {
                request.UserId = currentUserId.Value;
                _context.DeliveryRequests.Add(request);
                _context.SaveChanges();
                return RedirectToAction("DeliveryRequest");
            }

            var requests = _context.DeliveryRequests.Where(r => r.UserId == currentUserId).ToList();
            return View("DeliveryRequest", requests);
        }

        public IActionResult Delete(int id)
        {
            var request = _context.DeliveryRequests.Find(id);
            if (request != null)
            {
                _context.DeliveryRequests.Remove(request);
                _context.SaveChanges();
            }
            return RedirectToAction("DeliveryRequest");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var request = _context.DeliveryRequests.FirstOrDefault(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);
        }

        [HttpPost]
        public IActionResult Edit(DeliveryRequest updatedRequest)
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId != null)
            {
                updatedRequest.UserId = currentUserId.Value;
            }
            if (ModelState.IsValid)
            {
                _context.DeliveryRequests.Update(updatedRequest);
                _context.SaveChanges();

                return RedirectToAction("DeliveryRequest");
            }

            return View(updatedRequest);
        }
    }
}



