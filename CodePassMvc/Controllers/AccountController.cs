using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Auth
        [HttpGet]
        public ActionResult Auth()
        {
            return View(new User());
        }

        // POST: /Account/AuthLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthLogin(User model)
        {
            // Basit demo kontrol (veritabanı yok)
            if (model.Username == "admin" && model.Password == "1234")
            {
                Session["User"] = model.Username;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ActiveTab = "login";
            ViewBag.Error = "Kullanıcı adı veya şifre yanlış!";
            return View("Auth", model);
        }

        // POST: /Account/AuthRegister
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AuthRegister(User model)
        {
            // Burada istersen ModelState validation ekleyebilirsin
            if (!ModelState.IsValid)
            {
                ViewBag.ActiveTab = "register";
                return View("Auth", model);
            }

            // Demo: kayıt başarılı gibi davran
            TempData["RegisterSuccess"] = "Kayıt işlemi başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Auth");
        }

        // /Account/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Auth");
        }
    }
}
