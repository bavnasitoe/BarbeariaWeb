using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BarbeariaWeb.Data;
using BarbeariaWeb.Models;

namespace BarbeariaWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CortesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CortesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Cortes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Corte>>> GetCorte()
        {
            return await _context.Corte.ToListAsync();
        }

        // GET: api/Cortes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Corte>> GetCorte(int id)
        {
            var corte = await _context.Corte.FindAsync(id);

            if (corte == null)
            {
                return NotFound();
            }

            return corte;
        }

        // PUT: api/Cortes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCorte(int id, Corte corte)
        {
            if (id != corte.Id)
            {
                return BadRequest();
            }

            _context.Entry(corte).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CorteExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Cortes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Corte>> PostCorte(Corte corte)
        {
            _context.Corte.Add(corte);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCorte", new { id = corte.Id }, corte);
        }

        // DELETE: api/Cortes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCorte(int id)
        {
            var corte = await _context.Corte.FindAsync(id);
            if (corte == null)
            {
                return NotFound();
            }

            _context.Corte.Remove(corte);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CorteExists(int id)
        {
            return _context.Corte.Any(e => e.Id == id);
        }
    }
}
