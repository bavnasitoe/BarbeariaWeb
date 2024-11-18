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
    public class BarbeariasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BarbeariasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Barbearias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Barbearia>>> GetBarbearia()
        {
            return await _context.Barbearia.ToListAsync();
        }

        // GET: api/Barbearias/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Barbearia>> GetBarbearia(int id)
        {
            var barbearia = await _context.Barbearia.FindAsync(id);

            if (barbearia == null)
            {
                return NotFound();
            }

            return barbearia;
        }

        // PUT: api/Barbearias/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBarbearia(int id, Barbearia barbearia)
        {
            if (id != barbearia.Id)
            {
                return BadRequest();
            }

            _context.Entry(barbearia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BarbeariaExists(id))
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

        // POST: api/Barbearias
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Barbearia>> PostBarbearia(Barbearia barbearia)
        {
            _context.Barbearia.Add(barbearia);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBarbearia", new { id = barbearia.Id }, barbearia);
        }

        // DELETE: api/Barbearias/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBarbearia(int id)
        {
            var barbearia = await _context.Barbearia.FindAsync(id);
            if (barbearia == null)
            {
                return NotFound();
            }

            _context.Barbearia.Remove(barbearia);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BarbeariaExists(int id)
        {
            return _context.Barbearia.Any(e => e.Id == id);
        }
    }
}
