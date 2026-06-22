using System;

namespace LibraryMS.ViewModels
{
    public class Query1ViewModel
    {
        public string StudentName { get; set; }
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; }
    }

    public class Query2ViewModel
    {
        public string BookTitle { get; set; }
        public int TotalTimesBorrowed { get; set; }
    }

    public class BorrowHistoryViewModel
    {
        public int RecordID { get; set; }
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
