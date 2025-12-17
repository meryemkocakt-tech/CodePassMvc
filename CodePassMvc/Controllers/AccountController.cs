using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class AccountController : Controller
    {
        
        private readonly CodePassContext db = new CodePassContext();

       
        public ActionResult Index()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return RedirectToAction("Profile", "Account");
        }

        
        [HttpGet]
        public ActionResult Auth()
        {
            
            ViewBag.ActiveTab = "login";
            return View(new User());
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthLogin(User model)
        {
            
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

            
            var user = db.Users.FirstOrDefault(u =>
                u.Username == model.Username &&
                u.Password == model.Password);

            if (user != null)
            {
                Session["User"] = user.Username;

                Session["FullName"] = (user.FirstName + " " + user.LastName).Trim();
                Session["Role"] = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;

                
                TempData["LoginSuccess"] = "Login successful! Welcome 👋";

                return RedirectToAction("Index", "Home");
            }

            
            ViewBag.ActiveTab = "login";
            ViewBag.Error = "Invalid username or password.";
            return View("Auth", model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthRegister(User model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

            
            bool usernameExists = db.Users.Any(u => u.Username == model.Username);
            if (usernameExists)
            {
                ModelState.AddModelError("Username", "This username is already taken.");
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

           
            if (string.IsNullOrWhiteSpace(model.Role))
                model.Role = "User";

            
            db.Users.Add(model);
            db.SaveChanges();

            
            TempData["RegisterSuccess"] = "Registration successful! You can log in now.";
            return RedirectToAction("Auth");
        }

        
        public ActionResult Profile()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return View();
        }

       
        public ActionResult Orders()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return View();
        }

        
        public ActionResult Settings()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            return View();
        }

       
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
