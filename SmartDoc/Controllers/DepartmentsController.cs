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
    public class DepartmentsController : ControllerBase
    {
        private readonly SmartDocContext _context;

        public DepartmentsController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/Departments/1
        [HttpGet("{companyId}")]
        public async Task<ActionResult> GetDepartments(int companyId)
        {
            return Ok(await _context.Department.Where(e => e.CompanyId == companyId).Select(s => new {
                s.Code,
                s.NameBs,
                s.NameEn,
                s.Description,
                s.Phone,
                s.Email,
                s.Image
            }).ToListAsync());
        }

        // GET: api/GetDepartmentFull/HE
        [HttpGet("GetDepartmentFull/{id}")]
        public async Task<ActionResult<Department>> GetDepartmentFull(string id)
        {
            var odjeli = await _context.Department.FindAsync(id);

            if (odjeli == null)
            {
                return NotFound();
            }

            return odjeli;
        }

        // PUT: api/Departments/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOdjeli(string id, Department odjeli)
        {
            if (id != odjeli.Code)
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
                if (!DepartmentsExists(id))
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

        // POST: api/Departments
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost]
        public async Task<ActionResult<Department>> PostOdjeli(Department odjeli)
        {
            _context.Department.Add(odjeli);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (DepartmentsExists(odjeli.Code))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetDepartments", new { id = odjeli.Code }, odjeli);
        }

        // DELETE: api/Departments/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<Department>> DeleteOdjeli(string id)
        {
            var odjeli = await _context.Department.FindAsync(id);
            if (odjeli == null)
            {
                return NotFound();
            }

            _context.Department.Remove(odjeli);
            await _context.SaveChangesAsync();

            return odjeli;
        }

        private bool DepartmentsExists(string id)
        {
            return _context.Department.Any(e => e.Code == id);
        }
    }
}
