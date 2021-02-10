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
                          join b in _context.Country on a.CountryId equals b.Id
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
                          diagnoses = "xxxxxxxxxxxxxxxxxxx"
                      };

            return Ok(await patient.SingleOrDefaultAsync());
        }
    }
}
