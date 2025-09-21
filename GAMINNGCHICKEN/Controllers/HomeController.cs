using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using GAMINNGCHICKEN;
using Microsoft.Ajax.Utilities;

namespace GAMINNGCHICKEN.Controllers
{
    public class HomeController : Controller
    {
        private GamingChickenEntities db = new GamingChickenEntities();

        public ActionResult Index(string query, int? category_ID)
        {
            var model = new GAMINNGCHICKEN.Gamken
            {
                // load defaults
                Markings = "",
                BroodCock = "",
                BMarkings = "",
                Owner1 = "",
                Pullets = "",
                FMarkings = "",
                Owner2 = "",
                Date = "",
                Gamken_Category_ID = category_ID ?? 0
            };

            CategoriesController _cat = new CategoriesController();

            // provide categories for dropdown
            ViewBag.Categories = db.Categories.Select(c => new SelectListItem
                                    {
                                        Value = c.Cat_ID.ToString(),
                                        Text = c.Cat_Name
                                    }).ToList();

            // preserve query for input value
            ViewBag.CurrentQuery = query;

            return View(model);
        }

        // POST: Gamken/Search (if you prefer POST)
        [HttpGet]
        public JsonResult Search(string query, int? Gamken_Category_ID)
        {
            GamkensController _gamken = new GamkensController();

            var model = _gamken.GetFilteredGamken(query, Gamken_Category_ID);

            // If AJAX request (JSON)
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                if (model != null)
                {
                    // Create a lightweight object representing the data you show in <dl>
                    var result = new
                    {
                        Markings = model.Markings,
                        BroodCock = model.BroodCock,
                        BMarkings = model.BMarkings,
                        Owner1 = model.Owner1,
                        Pullets = model.Pullets,
                        FMarkings = model.FMarkings,
                        Owner2 = model.Owner2,
                        Date = model.Date,
                        Gamken_Category_ID = model.Gamken_Category_ID
                    };
                    return Json(result, JsonRequestBehavior.AllowGet);

                }
            }

            return null;
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}