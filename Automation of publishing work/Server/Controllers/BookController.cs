using Automation_of_publishing_work.Server.Services;
using Automation_of_publishing_work.Server.Models;
using Automation_of_publishing_work.Server.DTO.Book;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Automation_of_publishing_work.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService bookService;

        public BookController(BookService bookService)
        {
            this.bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await bookService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await bookService.GetByIdAsync(id);
            return book == null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Book book)
        {
            var created = await bookService.AddAsync(book);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateBookDto dto)
        {
            var updated = await bookService.UpdateAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpPost("{id}/addPrintRun")]
        public async Task<IActionResult> AddPrintRun(int id, PrintRunDto dto)
        {
            var updated = await bookService.AddPrintRunAsync(id, dto.Count);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await bookService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
