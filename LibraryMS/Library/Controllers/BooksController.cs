using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LibraryMS.Models;
using LibraryMS.Filters;

namespace LibraryMS.Controllers
{
    [SessionAuthorize(Role = "Admin")]
    public class BooksController : Controller
    {
        private LibraryDBEntities db = new LibraryDBEntities();

        // GET: Books
        public ActionResult Index()
        {
            var books = db.Books.ToList();
            return View(books);
        }

        // GET: Books/Create
        public ActionResult Create()
        {
            return View(new Book());
        }

        // POST: Books/Create
        [HttpPost]
        public ActionResult Create(Book book, HttpPostedFileBase CoverImageFile)
        {
            if (ModelState.IsValid)
            {
                if (CoverImageFile != null && CoverImageFile.ContentLength > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(CoverImageFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                    CoverImageFile.SaveAs(path);
                    book.CoverImage = "/Uploads/" + fileName;
                }

                db.Books.Add(book);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // GET: Books/Edit/5
        public ActionResult Edit(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        public ActionResult Edit(Book book, HttpPostedFileBase CoverImageFile)
        {
            if (ModelState.IsValid)
            {
                var existing = db.Books.Find(book.BookID);
                if (existing == null) return HttpNotFound();

                existing.Title = book.Title;
                existing.Author = book.Author;

                if (CoverImageFile != null && CoverImageFile.ContentLength > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(CoverImageFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                    CoverImageFile.SaveAs(path);
                    existing.CoverImage = "/Uploads/" + fileName;
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        // GET: Books/Delete/5
        public ActionResult Delete(int id)
        {
            var book = db.Books.Find(id);
            if (book == null) return HttpNotFound();
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var book = db.Books.Find(id);
            db.Books.Remove(book);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
