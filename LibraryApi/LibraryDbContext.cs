using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi
{
    public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
    }
}
