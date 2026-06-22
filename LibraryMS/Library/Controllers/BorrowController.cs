using System;
using System.Linq;
using System.Web.Mvc;
using LibraryMS.Models;
using LibraryMS.Filters;
using LibraryMS.ViewModels;

namespace LibraryMS.Controllers
{
    [SessionAuthorize] // any logged in user
    public class BorrowController : Controller
    {
        private LibraryDBEntities db = new LibraryDBEntities();

        // GET: Borrow  (list of all books available to borrow)
        public ActionResult Index()
        {
            var books = db.Books.ToList();
            return View(books);
        }

        // POST: Borrow/BorrowBook/5
        [HttpPost]
        public ActionResult BorrowBook(int bookId)
        {
            int userId = (int)Session["UserID"];

            var record = new BorrowRecord
            {
                UserID = userId,
                BookID = bookId,
                BorrowDate = DateTime.Now,
                ReturnDate = null
            };

            db.BorrowRecords.Add(record);
            db.SaveChanges();
            return RedirectToAction("History");
        }

        // POST: Borrow/ReturnBook/5  (recordId)
        [HttpPost]
        public ActionResult ReturnBook(int recordId)
        {
            var record = db.BorrowRecords.Find(recordId);
            if (record != null && record.ReturnDate == null)
            {
                record.ReturnDate = DateTime.Now;
                db.SaveChanges();
            }
            return RedirectToAction("History");
        }

        // GET: Borrow/History  (current student's history)
        public ActionResult History()
        {
            int userId = (int)Session["UserID"];
            var history = db.BorrowRecords
                .Where(r => r.UserID == userId)
                .OrderByDescending(r => r.BorrowDate)
                .Select(r => new BorrowHistoryViewModel
                {
                    RecordID = r.RecordID,
                    BookTitle = r.Book.Title,
                    BorrowDate = r.BorrowDate,
                    ReturnDate = r.ReturnDate
                }).ToList();

            return View(history);
        }

        // ===========================================================
        // REQUIRED LINQ JOIN QUERIES (Admin reports)
        // ===========================================================

        // QUERY 1: Student Name, Book Title, Borrow Date
        [SessionAuthorize(Role = "Admin")]
        public ActionResult Query1_StudentBookBorrowDate()
        {
            var result = (from r in db.BorrowRecords
                          join u in db.Users on r.UserID equals u.UserID
                          join b in db.Books on r.BookID equals b.BookID
                          select new Query1ViewModel
                          {
                              StudentName = u.Name,
                              BookTitle = b.Title,
                              BorrowDate = r.BorrowDate
                          }).ToList();

            return View(result);
        }

        // QUERY 2: Book Title, Total Times Borrowed
        [SessionAuthorize(Role = "Admin")]
        public ActionResult Query2_BookBorrowCount()
        {
            var result = (from b in db.Books
                          join r in db.BorrowRecords on b.BookID equals r.BookID into borrows
                          select new Query2ViewModel
                          {
                              BookTitle = b.Title,
                              TotalTimesBorrowed = borrows.Count()
                          }).ToList();

            return View(result);
        }

        // QUERY 3: Students who never borrowed any book
        [SessionAuthorize(Role = "Admin")]
        public ActionResult Query3_StudentsNeverBorrowed()
        {
            var result = (from u in db.Users
                          where u.Role == "Student"
                          join r in db.BorrowRecords on u.UserID equals r.UserID into userBorrows
                          where !userBorrows.Any()
                          select u).ToList();

            return View(result);
        }
    }
}
