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
    public class KorisnicisController : ControllerBase
    {
        private readonly SmartDocContext _context;

        public KorisnicisController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/Korisnicis/GetDoctors
        [HttpGet("GetDoctors")]
        public async Task<ActionResult> GetDoctors()
        {
            var doc = from a in _context.Korisnici
                        join b in _context.Odjeli on a.Odjel equals b.Sifra
                        where a.Doktor == true && a.Aktivan == true
                        select new
                        {
                            id = a.Id,
                            name = a.ImePrezime,
                            email = a.Mail,
                            mobile = a.Telefon,
                            address = a.Adresa,
                            department = a.Odjel,
                            departmentBS = b.NazivBs,
                            departmentEN = b.NazivEn,
                            specialization = a.Specijalizacija,
                            img = a.Slika,
                            date = a.VrijemeKreiranja
                        };

            return Ok(await doc.ToListAsync());
        }

        // GET: api/Korisnicis/GetDoctorFull/2
        [HttpGet("GetDoctorFull/{id}")]
        public async Task<ActionResult> GetDoctorFull(int id)
        {
            var doc = from a in _context.Korisnici
                      join b in _context.Odjeli on a.Odjel equals b.Sifra
                      where a.Id == id && a.Aktivan == true
                      select new
                      {
                          id = a.Id,
                          name = a.ImePrezime,
                          email = a.Mail,
                          mobile = a.Telefon,
                          address = a.Adresa,
                          department = a.Odjel,
                          departmentBS = b.NazivBs,
                          departmentEN = b.NazivEn,
                          specialization = a.Specijalizacija,
                          img = a.Slika,
                          date = a.VrijemeKreiranja,
                          gender = a.Pol,
                          birth = a.Rodjendan,
                          education = a.Edukacija,
                          about = a.Opis,
                          expiriance = a.Iskustvo,
                          degree = a.Diploma
                      };

            return Ok(await doc.ToListAsync());
        }

        // GET: api/Korisnicis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Korisnici>>> GetKorisnici()
        {
            return await _context.Korisnici.ToListAsync();
        }

        // GET: api/Korisnicis/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Korisnici>> GetKorisnici(int id)
        {
            var korisnici = await _context.Korisnici.FindAsync(id);

            if (korisnici == null)
            {
                return NotFound();
            }

            return korisnici;
        }

        // PUT: api/Korisnicis/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKorisnici(int id, Korisnici korisnici)
        {
            if (id != korisnici.Id)
            {
                return BadRequest();
            }

            _context.Entry(korisnici).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KorisniciExists(id))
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

        // POST: api/Korisnicis
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost]
        public async Task<ActionResult<Korisnici>> PostKorisnici(Korisnici korisnici)
        {
            _context.Korisnici.Add(korisnici);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetKorisnici", new { id = korisnici.Id }, korisnici);
        }

        // DELETE: api/Korisnicis/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Korisnici>> DeleteKorisnici(int id)
        {
            var korisnici = await _context.Korisnici.FindAsync(id);
            if (korisnici == null)
            {
                return NotFound();
            }

            _context.Korisnici.Remove(korisnici);
            await _context.SaveChangesAsync();

            return korisnici;
        }

        private bool KorisniciExists(int id)
        {
            return _context.Korisnici.Any(e => e.Id == id);
        }
    }
}
