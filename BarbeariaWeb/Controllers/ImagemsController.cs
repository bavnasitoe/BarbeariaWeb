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
    public class ImagemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ImagemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Imagems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Imagem>>> GetImagem()
        {
            return await _context.Imagem.ToListAsync();
        }

        // GET: api/Imagems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Imagem>> GetImagem(int id)
        {
            var imagem = await _context.Imagem.FindAsync(id);

            if (imagem == null)
            {
                return NotFound();
            }

            return imagem;
        }

        // PUT: api/Imagems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutImagem(int id, Imagem imagem)
        {
            if (id != imagem.id)
            {
                return BadRequest();
            }

            _context.Entry(imagem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ImagemExists(id))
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

        // POST: api/Imagems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Imagem>> PostImagem(Imagem imagem)
        {
            _context.Imagem.Add(imagem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetImagem", new { id = imagem.id }, imagem);
        }

        // DELETE: api/Imagems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteImagem(int id)
        {
            var imagem = await _context.Imagem.FindAsync(id);
            if (imagem == null)
            {
                return NotFound();
            }

            _context.Imagem.Remove(imagem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ImagemExists(int id)
        {
            return _context.Imagem.Any(e => e.id == id);
        }
    }
}
