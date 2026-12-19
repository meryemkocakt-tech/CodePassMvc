using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Helpers;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class AccountController : Controller
    {
        private const int MinPasswordLength = 6;

        private readonly CodePassContext db = new CodePassContext();

        public ActionResult Index()
        {
            return RedirectToAction(Session["User"] == null ? "Auth" : "Profile");
        }

        // GET: /Account/Auth            -> giriş
        // GET: /Account/Auth?mode=register -> kayıt
        [HttpGet]
        public ActionResult Auth(string err, string mode)
        {
            if (Session["User"] != null)
                return RedirectToAction("Index", "Home");

            ViewBag.ActiveTab = mode == "register" ? "register" : "login";

            if (err == "csrf")
                ViewBag.Error = Lang.T("Oturumun zaman aşımına uğradı. Sayfayı yenileyip tekrar dene.", "Your session expired. Please refresh the page and try again.");
            else if (TempData["LoginRequired"] != null)
                ViewBag.Info = Lang.T("Ödemeye devam etmek için giriş yap.", "Please log in to continue to checkout.");

            return View(new User());
        }

        [HttpPost]
        public ActionResult AuthLogin(string username, string password)
        {
            username = (username ?? "").Trim();

            if (username.Length == 0 || string.IsNullOrEmpty(password))
                return LoginError(username, Lang.T("Kullanıcı adını ve şifreni gir.", "Enter your username and password."));

            var user = db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null || !PasswordHasher.Verify(password, user.Password))
                return LoginError(username, Lang.T("Kullanıcı adı ya da şifre hatalı.", "Incorrect username or password."));

            // Eski düz metin şifreleri ilk başarılı girişte hash'e çeviriyoruz.
            if (!PasswordHasher.IsHashed(user.Password))
            {
                user.Password = PasswordHasher.Hash(password);
                db.SaveChanges();
            }

            // Sitede hiç admin yoksa (ör. bu özellik eklenmeden önce kaydolunmuşsa) giriş yapan ilk kişi admin olur.
            if (user.Role != "Admin" && !db.Users.Any(u => u.Role == "Admin"))
            {
                user.Role = "Admin";
                db.SaveChanges();
            }

            return SignIn(user, Lang.T("Hoş geldin, ", "Welcome, ") + FirstName(user) + " 👋");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthRegister(User model)
        {
            // Formda olmayan alanlar doğrulanmasın.
            foreach (var key in new[] { "Role", "Id", "BirthDate", "NationalId", "PhoneNumber" })
                ModelState.Remove(key);

            model.Username = (model.Username ?? "").Trim();
            model.Email = (model.Email ?? "").Trim();

            if (!string.IsNullOrEmpty(model.Password) && model.Password.Length < MinPasswordLength)
                ModelState.AddModelError("Password", "short");

            if (model.Username.Length > 0 && db.Users.Any(u => u.Username == model.Username))
                ModelState.AddModelError("Username", "taken");

            if (model.Email.Length > 0 && db.Users.Any(u => u.Email == model.Email))
                ModelState.AddModelError("Email", "taken");

            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

            // Rol formdan alınmaz: aksi halde biri isteğe Role=Admin ekleyip kendini admin yapabilir.
            // Sitede henüz hiç admin yoksa ilk kaydolan kişi admin olur; sonrakileri admin panelinden yetkilendirir.
            model.Role = db.Users.Any(u => u.Role == "Admin") ? "User" : "Admin";
            model.Password = PasswordHasher.Hash(model.Password);
            model.NationalId = null;

            db.Users.Add(model);
            db.SaveChanges();

            return SignIn(model, Lang.T("Hesabın oluşturuldu, hoş geldin ", "Your account is ready, welcome ") + FirstName(model) + " 🎉");
        }

        public ActionResult Profile()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth");

            var username = Session["User"].ToString();
            var user = db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                Session.Clear();
                return RedirectToAction("Auth");
            }

            ViewBag.OrderCount = db.Orders.Count(o => o.Username == username);
            return View(user);
        }

        public ActionResult Orders()
        {
            if (Session["User"] == null)
                return RedirectToAction("Auth");

            var username = Session["User"].ToString();
            var orders = db.Orders
                .Include(o => o.Items)
                .Include(o => o.Artist)
                .Where(o => o.Username == username)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        // Ayarlar sayfası profille aynı bilgileri tekrar ediyordu; tek sayfada birleştirildi.
        public ActionResult Settings()
        {
            return RedirectToAction("Profile");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        private ActionResult LoginError(string username, string message)
        {
            ViewBag.ActiveTab = "login";
            ViewBag.Error = message;
            return View("Auth", new User { Username = username });
        }

        private ActionResult SignIn(User user, string welcome)
        {
            Session["User"] = user.Username;
            Session["FullName"] = ((user.FirstName ?? "") + " " + (user.LastName ?? "")).Trim();
            Session["Role"] = string.IsNullOrWhiteSpace(user.Role) ? "User" : user.Role;
            TempData["LoginSuccess"] = welcome;

            // Ödeme sırasında girişe yönlendirildiyse kaldığı yere dön.
            var returnUrl = Session["ReturnUrl"] as string;
            Session["ReturnUrl"] = null;
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        private static string FirstName(User user)
        {
            return string.IsNullOrWhiteSpace(user.FirstName) ? user.Username : user.FirstName.Trim();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
