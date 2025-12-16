using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class AccountController : Controller
    {
        // 🔹 Entity Framework context
        private readonly CodePassContext db = new CodePassContext();

        // ✅ GET: /Account  (Fix: /Account 404 -> Index action)
        public ActionResult Index()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return RedirectToAction("Profile", "Account");
        }

        // GET: /Account/Auth
        [HttpGet]
        public ActionResult Auth()
        {
            // Sayfa ilk açıldığında login tab aktif olsun
            ViewBag.ActiveTab = "login";
            return View(new User());
        }

        // POST: /Account/AuthLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthLogin(User model)
        {
            // ✅ IMPORTANT FIX:
            // Login form only posts Username + Password.
            // User model has other [Required] fields (FirstName/LastName/Email),
            // so ModelState becomes invalid and login never runs.
            ModelState.Remove("FirstName");
            ModelState.Remove("LastName");
            ModelState.Remove("Email");
            ModelState.Remove("Role");
            ModelState.Remove("Id");

            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "login";
                ViewBag.Error = "Please enter your username and password.";
                return View("Auth", model);
            }

            // 🔍 Find user in database
            var user = db.Users.FirstOrDefault(u =>
                u.Username == model.Username &&
                u.Password == model.Password);

            if (user != null)
            {
                Session["User"] = user.Username;

                Session["FullName"] = (user.FirstName + " " + user.LastName).Trim();
                Session["Role"] = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;

                // ✅ ENGLISH UI MESSAGE
                TempData["LoginSuccess"] = "Login successful! Welcome 👋";

                return RedirectToAction("Index", "Home");
            }

            // Login failed
            ViewBag.ActiveTab = "login";
            ViewBag.Error = "Invalid username or password.";
            return View("Auth", model);
        }

        // POST: /Account/AuthRegister
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthRegister(User model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

            // 🔁 Username already exists?
            bool usernameExists = db.Users.Any(u => u.Username == model.Username);
            if (usernameExists)
            {
                ModelState.AddModelError("Username", "This username is already taken.");
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

            // ✅ Default role
            if (string.IsNullOrWhiteSpace(model.Role))
                model.Role = "User";

            // ✅ Save new user
            db.Users.Add(model);
            db.SaveChanges();

            // ✅ ENGLISH UI MESSAGE
            TempData["RegisterSuccess"] = "Registration successful! You can log in now.";
            return RedirectToAction("Auth");
        }

        // GET: /Account/Profile
        public ActionResult Profile()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return View();
        }

        // GET: /Account/Orders
        public ActionResult Orders()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return View();
        }

        // GET: /Account/Settings
        public ActionResult Settings()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return View();
        }

        // GET: /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Auth");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
