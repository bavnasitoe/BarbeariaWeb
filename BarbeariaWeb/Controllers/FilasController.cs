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
    public class FilasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FilasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Filas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Fila>>> GetFila()
        {
            return await _context.Fila.ToListAsync();
        }

        // GET: api/Filas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Fila>> GetFila(int id)
        {
            var fila = await _context.Fila.FindAsync(id);

            if (fila == null)
            {
                return NotFound();
            }

            return fila;
        }

        // PUT: api/Filas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFila(int id, Fila fila)
        {
            if (id != fila.Id)
            {
                return BadRequest();
            }

            _context.Entry(fila).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FilaExists(id))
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

        // POST: api/Filas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Fila>> PostFila(Fila fila)
        {
            _context.Fila.Add(fila);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFila", new { id = fila.Id }, fila);
        }

        // DELETE: api/Filas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFila(int id)
        {
            var fila = await _context.Fila.FindAsync(id);
            if (fila == null)
            {
                return NotFound();
            }

            _context.Fila.Remove(fila);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FilaExists(int id)
        {
            return _context.Fila.Any(e => e.Id == id);
        }
    }
}
