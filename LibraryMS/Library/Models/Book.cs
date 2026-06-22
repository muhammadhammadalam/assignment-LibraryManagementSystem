using System.ComponentModel.DataAnnotations;

namespace LibraryMS.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        public string CoverImage { get; set; } // stores relative path e.g. /Uploads/xyz.jpg
    }
}
