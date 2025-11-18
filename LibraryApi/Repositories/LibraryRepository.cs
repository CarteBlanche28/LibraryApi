using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private readonly LibraryDbContext _context;

        public LibraryRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAll()
        {
            return _context.Books.Include(b => b.Author).ToList();
        }

        public void Add(Book book)
        {
            var existingAuthor = _context.BookAuthors
            .FirstOrDefault(a => a.FullName == book.Author.FullName);

            if (existingAuthor != null)
            {
                book.Author = existingAuthor;
            }
            else
            {
                book.Author.Id = Guid.NewGuid().ToString();
                _context.BookAuthors.Add(book.Author);
            }

            book.Id = Guid.NewGuid().ToString();
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public Book Find(string key)
        {
            return _context.Books.Include(b => b.Author).FirstOrDefault(b => b.Id == key);
        }

        public Book Remove(string key)
        {
            var book = _context.Books.Find(key);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
            return book;
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public IEnumerable<BookAuthor> GetAllAuthors()
        {
            return _context.BookAuthors.ToList();
        }
    }
}
