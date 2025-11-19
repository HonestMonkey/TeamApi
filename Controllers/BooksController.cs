using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamApi.Data;
using TeamApi.Models;

namespace TeamApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BooksController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> Get(int? id)
        {
            if (id == null || id == 0)
                return Ok(await _db.Books.Take(5).ToListAsync());

            var item = await _db.Books.FindAsync(id.Value);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> Post(Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = book.BookId }, book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Book book)
        {
            if (id != book.BookId) return BadRequest();
            _db.Entry(book).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); } catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Books.AnyAsync(e => e.BookId == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Books.FindAsync(id);
            if (e == null) return NotFound();
            _db.Books.Remove(e);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
