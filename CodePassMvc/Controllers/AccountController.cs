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

        public ActionResult Auth(string err)
        {
<<<<<<< HEAD
            
=======
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
            ViewBag.ActiveTab = "login";

            if (err == "csrf")
            {
                ViewBag.Error = "Your session expired. Please refresh the page and try again.";
            }

            return View(new User());
        }

<<<<<<< HEAD
        
=======

        // POST: /Account/AuthLogin
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
        [HttpPost]
        public ActionResult AuthLogin(User model)
        {
<<<<<<< HEAD
            
=======
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
            ModelState.Remove("FirstName");
            ModelState.Remove("LastName");
            ModelState.Remove("Email");
            ModelState.Remove("Role");
            ModelState.Remove("Id");
            ModelState.Remove("BirthDate");
            ModelState.Remove("NationalId");
            ModelState.Remove("PhoneNumber");

            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "login";
                ViewBag.Error = "Please enter your username and password.";
                return View("Auth", model);
            }

<<<<<<< HEAD
            
=======
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
            var user = db.Users.FirstOrDefault(u =>
                u.Username == model.Username &&
                u.Password == model.Password);

            if (user == null)
            {
<<<<<<< HEAD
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

        
=======
                ViewBag.ActiveTab = "login";
                ViewBag.Error = "Invalid username or password.";
                return View("Auth", model);
            }

            Session["User"] = user.Username;
            Session["FullName"] = (user.FirstName + " " + user.LastName).Trim();
            Session["Role"] = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;

            return RedirectToAction("Index", "Home");
        }



        // POST: /Account/AuthRegister
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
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

<<<<<<< HEAD
        
=======
        // GET: /Account/Profile
        // GET: /Account/Profile
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
        public ActionResult Profile()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            var username = Session["User"].ToString();
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user == null)
            {
                Session.Clear();
                return RedirectToAction("Auth", "Account");
            }

            return View(user);
        }

<<<<<<< HEAD
       
=======

        // GET: /Account/Orders
>>>>>>> 1b449bb1b4b4a6f37ea017509acceabfd6cbbebc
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
