using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class ConcertController : Controller
    {
        public ActionResult Detail(string artist, int id)
        {
            var concert = ConcertData.Concerts.FirstOrDefault(x => x.Id == id);
            return View(concert);
        }
    }
}
