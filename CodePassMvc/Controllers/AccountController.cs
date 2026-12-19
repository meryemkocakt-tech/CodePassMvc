using System.Data.Entity;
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
            ViewBag.ActiveTab = "login";

            if (err == "csrf")
                ViewBag.Error = "Your session expired. Please refresh the page and try again.";
            else if (TempData["LoginRequired"] != null)
                ViewBag.Error = TempData["LoginRequired"];

            return View(new User());
        }

        [HttpPost]
        public ActionResult AuthLogin(User model)
        {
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

            var user = db.Users.FirstOrDefault(u => u.Username == model.Username);

            if (user == null || !PasswordHasher.Verify(model.Password, user.Password))
            {
                ViewBag.ActiveTab = "login";
                ViewBag.Error = "Invalid username or password.";
                return View("Auth", model);
            }

            // Eski düz metin şifreleri ilk başarılı girişte hash'e çeviriyoruz.
            if (!PasswordHasher.IsHashed(user.Password))
            {
                user.Password = PasswordHasher.Hash(model.Password);
                db.SaveChanges();
            }

            Session["User"] = user.Username;
            Session["FullName"] = (user.FirstName + " " + user.LastName).Trim();
            Session["Role"] = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;

            TempData["LoginSuccess"] = "Login successful! Welcome 👋";

            // Ödeme sırasında girişe yönlendirildiyse kaldığı yere dön.
            var returnUrl = Session["ReturnUrl"] as string;
            Session["ReturnUrl"] = null;
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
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

            // Rol formdan alınmaz: aksi halde biri isteğe Role=Admin ekleyip kendini admin yapabilir.
            model.Role = "User";
            model.Password = PasswordHasher.Hash(model.Password);

            db.Users.Add(model);
            db.SaveChanges();

            TempData["RegisterSuccess"] = "Registration successful! You can log in now.";
            return RedirectToAction("Auth");
        }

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

        public ActionResult Orders()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth", "Account");

            var username = Session["User"].ToString();
            var orders = db.Orders
                .Include("Items")
                .Include("Artist")
                .Where(o => o.Username == username)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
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
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
