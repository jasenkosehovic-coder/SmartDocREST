using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartDoc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartDoc.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly SmartDocContext _context;

        public PatientsController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/Patients/GetPatients/1
        [HttpGet("GetPatients/{companyId}")]
        public async Task<ActionResult> GetPatients(int companyId)
        {
            var pacient = from a in _context.Patients
                          where a.CompanyId == companyId
                          select new
                          {
                              a.Id,
                              a.Name,
                              a.Gender,
                              age = DateTime.Now.Year - a.Birthday.Value.Year,
                              a.Address,
                              a.City,
                              a.Phone,
                              a.Email,
                              a.BloodGroup,
                              a.Status,
                              a.Ssn,
                              a.Married
                          };

            return Ok(await pacient.ToListAsync());
        }

        // DELETE: api/Patients/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<User>> DeletePatients(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return Ok(true);
        }

        // GET: api/Patients/GetPatientFull/2
        [HttpGet("GetPatientFull/{id}")]
        public async Task<ActionResult> GetPatientFull(int id)
        {
            var patient = from a in _context.Patients
                          join b in _context.Country on a.CountryId equals b.Id into ab
                          from b in ab.DefaultIfEmpty()
                          where a.Id == id
                      select new
                      {
                          a.Id,
                          a.Name,
                          a.Email,
                          a.Phone,
                          a.Address,
                          a.CreationDate,
                          a.Gender,
                          a.Birthday,
                          a.City,
                          a.Title,
                          a.Status,
                          a.BloodGroup,
                          a.Married,
                          a.CompanyId,
                          a.Ssn,
                          a.CountryId,
                          age = DateTime.Now.Year - a.Birthday.Value.Year,
                          countryBS = b.NameBs,
                          countryEN = b.NameEn,
                          a.Diagnoses
                      };

            return Ok(await patient.SingleOrDefaultAsync());
        }

        // POST: api/Patients/createPatient
        [HttpPost("createPatient")]
        public async Task<ActionResult> createPatient([FromBody] Patients patiient)
        {
            patiient.CreationDate = DateTime.Now;
            _context.Patients.Add(patiient);
            await _context.SaveChangesAsync();

            return Ok(patiient);
        }

        // PUT: api/Patients/updateFullPatient
        [HttpPut("updateFullPatient/{id}")]
        public async Task<IActionResult> updateFullPatient([FromBody] Patients patient, int id)
        {
            try
            {
                var pat = await _context.Patients.FindAsync(id);
                if (pat == null)
                    return NotFound();

                pat.Name = patient.Name;
                pat.Gender = patient.Gender;
                pat.Phone = patient.Phone;
                pat.City = patient.City;
                pat.Address = patient.Address;
                pat.Email = patient.Email;
                pat.Birthday = patient.Birthday;
                pat.BloodGroup = patient.BloodGroup;
                pat.Status = patient.Status;
                pat.Ssn = patient.Ssn;
                pat.Married = patient.Married;
                pat.ModifierId = patient.ModifierId;
                pat.ModificationDate = DateTime.Now;
                pat.CountryId = patient.CountryId;
                pat.Title = patient.Title;
                pat.Diagnoses = patient.Diagnoses;

                await _context.SaveChangesAsync();
                return Ok(pat);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Exists(patient.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        private bool Exists(int id)
        {
            return _context.Patients.Any(e => e.Id == id);
        }
    }
}
