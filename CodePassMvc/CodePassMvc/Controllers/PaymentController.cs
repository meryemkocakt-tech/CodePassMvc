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

        
        [HttpPost]
        public ActionResult Pay(PaymentViewModel model)
        {
            

            TempData["PaymentAmount"] =
                (Session["cart"] as List<CartItem>)?.Sum(x => x.Price);

            return RedirectToAction("ThreeDSecure");
        }

        
        public ActionResult ThreeDSecure()
        {
            return View();
        }

       
        [HttpPost]
        public ActionResult Confirm3D()
        {
            
            Session["cart"] = null;
            return View("Success");
        }

        public ActionResult Success()
        {
            return View();
        }
    }
}
