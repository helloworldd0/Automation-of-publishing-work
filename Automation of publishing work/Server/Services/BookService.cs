using Automation_of_publishing_work.Server.Data;
using Automation_of_publishing_work.Server.DTO.Book;
using Automation_of_publishing_work.Server.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Automation_of_publishing_work.Server.Services
{
    public class BookService
    {
        private readonly PublishingDBContext context;

        public BookService(PublishingDBContext context)
        {
            this.context = context;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await context.Books.ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await context.Books.FindAsync(id);
        }

        public async Task<Book> AddAsync(Book book)
        {
            context.Books.Add(book);
            await context.SaveChangesAsync();
            return book;
        }

        public async Task<Book?> UpdateAsync(int id, UpdateBookDto dto)
        {
            var existing = await context.Books.FindAsync(id);
            if (existing == null) return null;

            existing.Title = dto.Title;
            existing.Author = dto.Author;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.Count = dto.Count;

            await context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await context.Books.FindAsync(id);
            if (book == null) return false;

            context.Books.Remove(book);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<Book?> AddPrintRunAsync(int id, int count)
        {
            var book = await context.Books.FindAsync(id);
            if (book == null) return null;

            book.Count += count;
            await context.SaveChangesAsync();

            return book;
        }
    }
}
