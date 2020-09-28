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
                            a.Id,
                            a.ImePrezime,
                            a.Mail,
                            a.Telefon,
                            a.Adresa,
                            a.Odjel,
                            departmentBS = b.NazivBs,
                            departmentEN = b.NazivEn,
                            a.Specijalizacija,
                            a.Slika,
                            a.VrijemeKreiranja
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
                          a.Id,
                          a.ImePrezime,
                          a.Mail,
                          a.Telefon,
                          a.Adresa,
                          a.Odjel,
                          departmentBS = b.NazivBs,
                          departmentEN = b.NazivEn,
                          a.Specijalizacija,
                          a.Slika,
                          a.VrijemeKreiranja,
                          a.Pol,
                          a.Rodjendan,
                          a.Edukacija,
                          a.Opis,
                          a.Iskustvo,
                          a.Diploma,
                          a.KorisnickoIme,
                          a.Lozinka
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

        // PUT: api/Korisnicis/update
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] Korisnici korisnik)
        {
            try
            {
                _context.Entry(korisnik).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return Ok(korisnik);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KorisniciExists(korisnik.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // POST: api/Korisnicis/create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost("createDoctor")]
        public async Task<ActionResult> create([FromBody] Korisnici korisnik)
        {
            korisnik.Aktivan = true;
            korisnik.Doktor = true;
            korisnik.VrijemeKreiranja = DateTime.Now;
            _context.Korisnici.Add(korisnik);
            await _context.SaveChangesAsync();

            return Ok(korisnik);
        }

        // DELETE: api/Korisnicis/5
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<Korisnici>> DeleteKorisnici(int id)
        {
            var korisnici = await _context.Korisnici.FindAsync(id);
            if (korisnici == null)
            {
                return NotFound();
            }

            _context.Korisnici.Remove(korisnici);
            await _context.SaveChangesAsync();

            return Ok(true);
        }

        private bool KorisniciExists(int id)
        {
            return _context.Korisnici.Any(e => e.Id == id);
        }
    }
}
