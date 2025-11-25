using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartWord.Data;
using SmartWord.Model;

namespace SmartWord.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoricoDeRecargasController : ControllerBase
    {
        private readonly APIContext _context;

        public HistoricoDeRecargasController(APIContext context)
        {
            _context = context;
        }

        // GET: api/HistoricoDeRecargas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistoricoDeRecarga>>> GetHistoricoDeRecarga()
        {
            return await _context.HistoricoDeRecarga.ToListAsync();
        }

        // GET: api/HistoricoDeRecargas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HistoricoDeRecarga>> GetHistoricoDeRecarga(Guid id)
        {
            var historicoDeRecarga = await _context.HistoricoDeRecarga.FindAsync(id);

            if (historicoDeRecarga == null)
            {
                return NotFound();
            }

            return historicoDeRecarga;
        }

        // PUT: api/HistoricoDeRecargas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistoricoDeRecarga(Guid id, HistoricoDeRecarga historicoDeRecarga)
        {
            if (id != historicoDeRecarga.HistoricoDeRecargaId)
            {
                return BadRequest();
            }

            _context.Entry(historicoDeRecarga).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HistoricoDeRecargaExists(id))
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

        // POST: api/HistoricoDeRecargas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<HistoricoDeRecarga>> PostHistoricoDeRecarga(HistoricoDeRecarga historicoDeRecarga)
        {
            _context.HistoricoDeRecarga.Add(historicoDeRecarga);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetHistoricoDeRecarga", new { id = historicoDeRecarga.HistoricoDeRecargaId }, historicoDeRecarga);
        }

        // DELETE: api/HistoricoDeRecargas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHistoricoDeRecarga(Guid id)
        {
            var historicoDeRecarga = await _context.HistoricoDeRecarga.FindAsync(id);
            if (historicoDeRecarga == null)
            {
                return NotFound();
            }

            _context.HistoricoDeRecarga.Remove(historicoDeRecarga);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool HistoricoDeRecargaExists(Guid id)
        {
            return _context.HistoricoDeRecarga.Any(e => e.HistoricoDeRecargaId == id);
        }
    }
}
