using System.Collections.Generic;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class CartController : Controller
    {
        public ActionResult Index()
        {
            var cart = Session["cart"] as List<CartItem> ?? new List<CartItem>();
            return View(cart);
        }
    }
}
