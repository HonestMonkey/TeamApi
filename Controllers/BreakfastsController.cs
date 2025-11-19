using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamApi.Data;
using TeamApi.Models;

namespace TeamApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BreakfastsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BreakfastsController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Breakfast>>> Get(int? id)
        {
            if (id == null || id == 0)
                return Ok(await _db.Breakfasts.Take(5).ToListAsync());

            var item = await _db.Breakfasts.FindAsync(id.Value);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Breakfast>> Post(Breakfast breakfast)
        {
            _db.Breakfasts.Add(breakfast);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = breakfast.BreakfastId }, breakfast);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Breakfast breakfast)
        {
            if (id != breakfast.BreakfastId) return BadRequest();
            _db.Entry(breakfast).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); } catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Breakfasts.AnyAsync(e => e.BreakfastId == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Breakfasts.FindAsync(id);
            if (e == null) return NotFound();
            _db.Breakfasts.Remove(e);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
