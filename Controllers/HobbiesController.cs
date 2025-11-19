using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamApi.Data;
using TeamApi.Models;

namespace TeamApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HobbiesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public HobbiesController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hobby>>> Get(int? id)
        {
            if (id == null || id == 0)
                return Ok(await _db.Hobbies.Take(5).ToListAsync());

            var item = await _db.Hobbies.FindAsync(id.Value);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<Hobby>> Post(Hobby hobby)
        {
            _db.Hobbies.Add(hobby);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = hobby.HobbyId }, hobby);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Hobby hobby)
        {
            if (id != hobby.HobbyId) return BadRequest();
            _db.Entry(hobby).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); } catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Hobbies.AnyAsync(e => e.HobbyId == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Hobbies.FindAsync(id);
            if (e == null) return NotFound();
            _db.Hobbies.Remove(e);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
