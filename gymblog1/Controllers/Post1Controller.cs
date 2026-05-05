using gymblog1.Models;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static gymblog1.Models.IdentityModels;

namespace gymblog1.Controllers
{
    [Authorize]
    public class Post1Controller : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private readonly PostService _service = new PostService();

        public ActionResult Index(string search, string sort, int page = 1)
        {
            var posts = _service.GetAll(search, sort, page);
            ViewBag.TodayMacros = db.MacroTrackers.OrderByDescending(m => m.Date).FirstOrDefault();
            return View(posts);
        }
        [HttpPost]
        public ActionResult SaveMacros(MacroTracker macros)
        {
            if (ModelState.IsValid)
            {
                macros.Date = DateTime.Now;
                db.MacroTrackers.Add(macros);
                db.SaveChanges();
                return RedirectToAction("TeretanaBlog");
            }
            return View("Stats", macros);
        }
       
        public ActionResult Details(int id)
        {
            var post = _service.GetById(id);
            return View(post);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Post post, HttpPostedFileBase image)
        {
            if (image != null && image.ContentLength > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var directoryPath = Server.MapPath("~/images");

                // Provjeri postoji li folder images, ako ne - kreiraj ga
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                var path = Path.Combine(directoryPath, fileName);
                image.SaveAs(path);

                post.ImagePath = "/images/" + fileName;
            }

            post.CreatedAt = DateTime.Now;
            _service.Add(post);
            return RedirectToAction("Index");
        }

        public ActionResult Like(int id)
        {
            _service.Like(id);
            var returnUrl = Request.UrlReferrer?.AbsolutePath;
            if (returnUrl != null && returnUrl.Contains("TeretanaBlog"))
                return RedirectToAction("TeretanaBlog");
            return RedirectToAction("Index");
        }
        public ActionResult Stats()
        {

            var lastMacros = db.MacroTrackers.OrderByDescending(m => m.Date).FirstOrDefault();
            return View(lastMacros ?? new MacroTracker());
        }
        public ActionResult TeretanaBlog()
        {
            var posts = _service.GetAll(null, null, 1);

            var lastEntry = db.MacroTrackers.OrderByDescending(m => m.Date).FirstOrDefault();

            ViewBag.TodayMacros = lastEntry;
            return View(posts);
        }
        public ActionResult Edit(int id)
        {
            var post = _service.GetById(id);
            if (post == null) return HttpNotFound();
            return View(post);
        }

        [HttpPost]
        public ActionResult Edit(Post post, HttpPostedFileBase image)
        {
            if (image != null && image.ContentLength > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var directoryPath = Server.MapPath("~/images");
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);
                var path = Path.Combine(directoryPath, fileName);
                image.SaveAs(path);
                post.ImagePath = "/images/" + fileName;
            }
            else
            {
                var existing = _service.GetById(post.Id);
                post.ImagePath = existing.ImagePath;
            }

            _service.Update(post);
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var post = _service.GetById(id);
            if (post == null) return HttpNotFound();
            return View(post);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}