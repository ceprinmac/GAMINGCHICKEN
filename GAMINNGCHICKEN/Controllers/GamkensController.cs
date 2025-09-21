using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using GAMINNGCHICKEN;

namespace GAMINNGCHICKEN.Controllers
{
    public class GamkensController : Controller
    {
        private GamingChickenEntities db = new GamingChickenEntities();

        // GET: Gamkens
        public ActionResult Index()
        {
            return View(db.Gamkens.ToList());
        }

        // GET: Gamkens/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Gamken gamken = db.Gamkens.Find(id);
            if (gamken == null)
            {
                return HttpNotFound();
            }
            return View(gamken);
        }

        // GET: Gamkens/Search/5
        public ActionResult Search()
        {
            return View();
        }

        public Gamken GetFilteredGamken(string query, int? Gamken_Category_ID)
        {
            // Start with base query
            IQueryable<Gamken> q = db.Gamkens;

            // Optional: filter by category
            if (Gamken_Category_ID != 0)
            {
                q = q.Where(g => g.Gamken_Category_ID == Gamken_Category_ID);
            }

            // Optional: search by query in relevant fields
            if (!string.IsNullOrWhiteSpace(query))
            {
                var qlower = query.Trim().ToLower();
                q = q.Where(g => (g.Markings != null && g.Markings.ToLower().Equals(qlower)) );
            }

            // Return a single matching record or null if none
            // If you expect multiple results, switch to FirstOrDefault() vs ToList() as needed.
            return q.FirstOrDefault();
        }

        // GET: Gamkens/Create
        public ActionResult Create()
        {
            ViewBag.Categories = db.Categories
                .Select(c => new SelectListItem { Value = c.Cat_ID.ToString(), Text = c.Cat_Name })
                .ToList();

            return View(new GAMINNGCHICKEN.Gamken());
        }

        // POST: Gamkens/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Gamken_ID,Markings,BroodCock,BMarkings,Owner1,Pullets,FMarkings,Owner2,Date,Gamken_Category_ID")] Gamken gamken)
        {
            if (ModelState.IsValid)
            {
                db.Gamkens.Add(gamken);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(gamken);
        }

        // GET: Gamkens/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Gamken gamken = db.Gamkens.Find(id);
            if (gamken == null)
            {
                return HttpNotFound();
            }
            return View(gamken);
        }

        // POST: Gamkens/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Gamken_ID,Markings,BroodCock,BMarkings,Owner1,Pullets,FMarkings,Owner2,Date,Gamken_Category_ID")] Gamken gamken)
        {
            if (ModelState.IsValid)
            {
                db.Entry(gamken).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(gamken);
        }

        // GET: Gamkens/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Gamken gamken = db.Gamkens.Find(id);
            if (gamken == null)
            {
                return HttpNotFound();
            }
            return View(gamken);
        }

        // POST: Gamkens/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Gamken gamken = db.Gamkens.Find(id);
            db.Gamkens.Remove(gamken);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
