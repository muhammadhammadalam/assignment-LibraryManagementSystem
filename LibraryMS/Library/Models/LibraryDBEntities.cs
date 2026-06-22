using System.Data.Entity;

namespace LibraryMS.Models
{
    // DB First: this context maps directly to LibraryDB created by Database_Backup.sql
    public class LibraryDBEntities : DbContext
    {
        public LibraryDBEntities() : base("name=LibraryDBEntities")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<BorrowRecord>().ToTable("BorrowRecords");
            base.OnModelCreating(modelBuilder);
        }
    }
}
