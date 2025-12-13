using System.Web.Mvc;

namespace CodePassMvc.Controllers
{
    public class PaymentController : Controller
    {
        // GET: Payment
        public ActionResult Index(string artist, string seats, int total)
        {
            ViewBag.Artist = artist;
            ViewBag.Seats = seats;
            ViewBag.Total = total;
            return View();
        }

        [HttpPost]
        public ActionResult Pay(string cardName, string cardNumber, string expiry, string cvv,
                                string artist, string seats, int total)
        {
            // MOCK PAYMENT CHECK
            if (!string.IsNullOrEmpty(cardNumber) && cardNumber.Length == 16)
            {
                return RedirectToAction("Success", new { artist, seats, total });
            }

            return RedirectToAction("Fail");
        }

        public ActionResult Success(string artist, string seats, int? total)
        {
            ViewBag.Artist = artist;
            ViewBag.Seats = seats;
            ViewBag.Total = total ?? 0;
            return View();
        }


        public ActionResult Fail()
        {
            return View();
        }
    }
}
