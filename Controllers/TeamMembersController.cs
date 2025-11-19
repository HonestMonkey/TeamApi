using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamApi.Data;
using TeamApi.Models;

namespace TeamApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamMembersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TeamMembersController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamMember>>> Get(int? id)
        {
            if (id == null || id == 0)
                return Ok(await _db.TeamMembers.Take(5).ToListAsync());

            var item = await _db.TeamMembers.FindAsync(id.Value);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<TeamMember>> Post(TeamMember member)
        {
            _db.TeamMembers.Add(member);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = member.TeamMemberId }, member);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, TeamMember member)
        {
            if (id != member.TeamMemberId) return BadRequest();
            _db.Entry(member).State = EntityState.Modified;
            try { await _db.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.TeamMembers.AnyAsync(e => e.TeamMemberId == id)) return NotFound();
                throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.TeamMembers.FindAsync(id);
            if (entity == null) return NotFound();
            _db.TeamMembers.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
