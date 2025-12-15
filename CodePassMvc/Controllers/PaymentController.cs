using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class PaymentController : Controller
    {
        public ActionResult Index()
        {
            var cart = Session["cart"] as List<CartItem>;

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(cart);
        }

        // KART FORMU POST
        [HttpPost]
        public ActionResult Pay(PaymentViewModel model)
        {
            // GERÇEK ÖDEME YOK
            // Sadece 3D Secure simülasyonuna geçiyoruz

            TempData["PaymentAmount"] =
                (Session["cart"] as List<CartItem>)?.Sum(x => x.Price);

            return RedirectToAction("ThreeDSecure");
        }

        // 3D Secure ekranı
        public ActionResult ThreeDSecure()
        {
            return View();
        }

        // 3D Secure onayı
        [HttpPost]
        public ActionResult Confirm3D()
        {
            // Fake doğrulama başarılı
            Session["cart"] = null;
            return View("Success");
        }

        public ActionResult Success()
        {
            return View();
        }
    }
}
