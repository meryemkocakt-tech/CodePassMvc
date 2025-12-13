using System.Collections.Generic;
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

        [HttpPost]
        public ActionResult Pay()
        {
            // Fake ödeme başarılı
            Session["cart"] = null;

            return View("Success");
        }
    }
}
