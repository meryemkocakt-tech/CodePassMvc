using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public ActionResult Login(User model)
        {
            // NOT: Burada gerçek bir veritabanı yok.
            // Örnek olsun diye sabit bir kullanıcı bırakıyorum.
            if (model.Username == "admin" && model.Password == "1234")
            {
                Session["User"] = model.Username;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Kullanıcı adı veya şifre yanlış!";
            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public ActionResult Register(User model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // NOT: Gerçek projede burada veritabanına kaydedersin.
            // Biz şimdilik sadece "kayıt başarılı" mesajı gösterip Login sayfasına yönlendiriyoruz.
            TempData["RegisterSuccess"] = "Kayıt işlemi başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Login");
        }

        // /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
