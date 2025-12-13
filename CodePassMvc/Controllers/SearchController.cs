using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CodePassMvc.Models;

namespace CodePassMvc.Controllers
{
    public class SearchController : Controller
    {
        public ActionResult Search(string term)
        {
            // Şimdilik sahte veri (DB yoksa)
            var concerts = ConcertData.Concerts;

            var results = concerts
                .Where(x => x.ArtistName.ToLower().Contains(term.ToLower()))
                .ToList();

            return PartialView("_SearchResults", results);
        }
    }
}
