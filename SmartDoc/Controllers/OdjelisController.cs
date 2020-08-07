using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartDoc.Models;

namespace SmartDoc.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class OdjelisController : ControllerBase
    {
        private readonly SmartDocContext _context;

        public OdjelisController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/Odjelis
        [HttpGet]
        public async Task<ActionResult> GetOdjeli()
        {
            return Ok(await _context.Odjeli.Select(s => new {
                Sifra = s.Sifra,
                NazivBs = s.NazivBs,
                NazivEn = s.NazivEn,
                Opis = s.Opis,
                Telefon = s.Telefon,
                Slika = s.Slika
            }).ToListAsync());
        }

        // GET: api/Odjelis/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Odjeli>> GetOdjeli(string id)
        {
            var odjeli = await _context.Odjeli.FindAsync(id);

            if (odjeli == null)
            {
                return NotFound();
            }

            return odjeli;
        }

        // PUT: api/Odjelis/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOdjeli(string id, Odjeli odjeli)
        {
            if (id != odjeli.Sifra)
            {
                return BadRequest();
            }

            _context.Entry(odjeli).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OdjeliExists(id))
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

        // POST: api/Odjelis
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost]
        public async Task<ActionResult<Odjeli>> PostOdjeli(Odjeli odjeli)
        {
            _context.Odjeli.Add(odjeli);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (OdjeliExists(odjeli.Sifra))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetOdjeli", new { id = odjeli.Sifra }, odjeli);
        }

        // DELETE: api/Odjelis/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Odjeli>> DeleteOdjeli(string id)
        {
            var odjeli = await _context.Odjeli.FindAsync(id);
            if (odjeli == null)
            {
                return NotFound();
            }

            _context.Odjeli.Remove(odjeli);
            await _context.SaveChangesAsync();

            return odjeli;
        }

        private bool OdjeliExists(string id)
        {
            return _context.Odjeli.Any(e => e.Sifra == id);
        }
    }
}
