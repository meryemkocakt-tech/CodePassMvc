using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class AccountController : Controller
    {
        // 🔹 Entity Framework context
        private readonly CodePassContext db = new CodePassContext();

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
            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "login";
                return View("Auth", model);
            }

            // 🔍 Kullanıcıyı veritabanından bul
            var user = db.Users
                         .FirstOrDefault(u =>
                             u.Username == model.Username &&
                             u.Password == model.Password);

            if (user != null)
            {
                // Giriş başarılı → kullanıcıyı session'a yaz
                Session["User"] = user.Username;
                return RedirectToAction("Index", "Home");
            }

            // Giriş hatalı
            ViewBag.ActiveTab = "login";
            ViewBag.Error = "Kullanıcı adı veya şifre yanlış!";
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

            // 🔁 Aynı kullanıcı adı var mı?
            bool usernameExists = db.Users.Any(u => u.Username == model.Username);
            if (usernameExists)
            {
                ModelState.AddModelError("Username", "Bu kullanıcı adı zaten kullanılıyor.");
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

            // ✅ Yeni kullanıcıyı kaydet
            db.Users.Add(model);
            db.SaveChanges();

            TempData["RegisterSuccess"] = "Kayıt işlemi başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Auth");
        }

        // /Account/Logout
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
