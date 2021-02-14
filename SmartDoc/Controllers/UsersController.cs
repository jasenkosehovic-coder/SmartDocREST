using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class UsersController : ControllerBase
    {
        private readonly SmartDocContext _context;

        public UsersController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/Users/GetStaff/1
        [HttpGet("GetStaff/{companyId}")]
        public async Task<ActionResult> GetStaff(int companyId)
        {
            var doc = from a in _context.User
                      join b in _context.Department on a.DepartmentId equals b.Code into ab
                      from b in ab.DefaultIfEmpty()
                      join c in _context.Title on a.TitleId equals c.Code into ac
                      from c in ac.DefaultIfEmpty()
                      where a.CompanyId == companyId
                      select new
                      {
                          a.Id,
                          a.Name,
                          a.Email,
                          a.Phone,
                          a.DepartmentId,
                          departmentBS = b.NameBs,
                          departmentEN = b.NameEn,
                          a.TitleId,
                          titleBS = c.NameBs,
                          titleEN = c.NameEn,
                          a.Specialization,
                          a.Admin,
                          a.Doctor,
                          a.Active
                      };

            return Ok(await doc.ToListAsync());
        }

        // GET: api/Users/GetDoctors/1
        [HttpGet("GetDoctors/{companyId}")]
        public async Task<ActionResult> GetDoctors(int companyId)
        {
            var doc = from a in _context.User
                      join b in _context.Department on a.DepartmentId equals b.Code into ab
                      from b in ab.DefaultIfEmpty()
                      join c in _context.Title on a.TitleId equals c.Code into ac
                      from c in ac.DefaultIfEmpty()
                      where a.Doctor == true && a.Active == true && a.CompanyId == companyId
                      select new
                      {
                          a.Id,
                          a.Name,
                          a.Email,
                          a.Phone,
                          a.Address,
                          a.DepartmentId,
                          departmentBS = b.NameBs,
                          departmentEN = b.NameEn,
                          a.Specialization,
                          a.CreationDate,
                          a.CompanyId,
                          a.TitleId,
                          titleBS = c.NameBs,
                          titleEN = c.NameEn,
                          a.Image
                      };

            return Ok(await doc.ToListAsync());
        }

        // GET: api/Users/GetDoctorFull/2
        [HttpGet("GetDoctorFull/{id}")]
        public async Task<ActionResult> GetDoctorFull(int id)
        {
            var doc = from a in _context.User
                      join b in _context.Department on a.DepartmentId equals b.Code into ab
                      from b in ab.DefaultIfEmpty()
                      join c in _context.Title on a.TitleId equals c.Code into ac
                      from c in ac.DefaultIfEmpty()
                      where a.Id == id && a.Active == true
                      select new
                      {
                          a.Id,
                          a.Name,
                          a.Email,
                          a.Phone,
                          a.Address,
                          a.DepartmentId,
                          departmentBS = b.NameBs,
                          departmentEN = b.NameEn,
                          a.Specialization,
                          a.CreationDate,
                          a.Gender,
                          a.Birthday,
                          a.Education,
                          a.Description,
                          a.Experience,
                          a.Degree,
                          a.UserName,
                          a.Password,
                          a.Active,
                          a.CompanyId,
                          a.TitleId,
                          titleBS = c.NameBs,
                          titleEN = c.NameEn,
                          a.Image
                      };

            return Ok(await doc.SingleOrDefaultAsync());
        }

        // GET: api/Users/GetStaffFull/2
        [HttpGet("GetStaffFull/{id}")]
        public async Task<ActionResult> GetStaffFull(int id)
        {
            var doc = from a in _context.User
                      join b in _context.Department on a.DepartmentId equals b.Code into ab
                      from b in ab.DefaultIfEmpty()
                      join c in _context.Title on a.TitleId equals c.Code into ac
                      from c in ac.DefaultIfEmpty()
                      where a.Id == id
                      select new
                      {
                          a.Id,
                          a.Name,
                          a.Email,
                          a.Phone,
                          a.Address,
                          a.DepartmentId,
                          departmentBS = b.NameBs,
                          departmentEN = b.NameEn,
                          a.Specialization,
                          a.CreationDate,
                          a.Gender,
                          a.Birthday,
                          a.Education,
                          a.Description,
                          a.Experience,
                          a.Degree,
                          a.UserName,
                          a.Password,
                          a.Active,
                          a.Doctor,
                          a.Admin,
                          a.CompanyId,
                          a.TitleId,
                          titleBS = c.NameBs,
                          titleEN = c.NameEn,
                          a.Image
                      };

            return Ok(await doc.SingleOrDefaultAsync());
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.User.ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUsers(int id)
        {
            var korisnici = await _context.User.FindAsync(id);

            if (korisnici == null)
            {
                return NotFound();
            }

            return korisnici;
        }

        // PUT: api/Users/updateDoc/2
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("updateDoc/{id}")]
        public async Task<IActionResult> updateDoc(int id, [FromBody] User korisnik)
        {
            try
            {
                var kor = await _context.User.FindAsync(id);
                if (kor == null)
                    return NotFound();
                //if (UsersNameExist(korisnik.UserName))
                //    return this.StatusCode(StatusCodes.Status409Conflict, "UserName alredy exist!!!");
                kor.Name = korisnik.Name;
                kor.UserName = korisnik.UserName;
                kor.Gender = korisnik.Gender;
                kor.Phone = korisnik.Phone;
                kor.Address = korisnik.Address;
                kor.DepartmentId = korisnik.DepartmentId;
                kor.TitleId = korisnik.TitleId;
                kor.Specialization = korisnik.Specialization;
                kor.Email = korisnik.Email;
                kor.ModifierId = korisnik.ModifierId;
                kor.ModificationDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return Ok(kor);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsersExists(korisnik.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // PUT: api/Users/updateStaff/2
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("updateStaff/{id}")]
        public async Task<IActionResult> UpdateStaff(int id, [FromBody] User korisnik)
        {
            try
            {
                var kor = await _context.User.FindAsync(id);
                if (kor == null)
                    return NotFound();
                //if (UsersNameExist(korisnik.UserName))
                //    return this.StatusCode(StatusCodes.Status409Conflict, "UserName alredy exist!!!");
                kor.Name = korisnik.Name;
                kor.UserName = korisnik.UserName;
                kor.Gender = korisnik.Gender;
                kor.Phone = korisnik.Phone;
                kor.Address = korisnik.Address;
                kor.DepartmentId = korisnik.DepartmentId;
                kor.TitleId = korisnik.TitleId;
                kor.Specialization = korisnik.Specialization;
                kor.Email = korisnik.Email;
                kor.ModifierId = korisnik.ModifierId;
                kor.ModificationDate = DateTime.Now;
                kor.Doctor = korisnik.Doctor;
                kor.Admin = korisnik.Admin;
                kor.Active = korisnik.Active;

                await _context.SaveChangesAsync();
                return Ok(kor);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsersExists(korisnik.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // PUT: api/Users/updateFullDoc
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("updateFullDoc")]
        public async Task<IActionResult> UpdateFullDoc([FromBody] User korisnik)
        {
            try
            {
                var kor = await _context.User.FindAsync(korisnik.Id);
                if (kor == null)
                    return NotFound();
                //if (UsersNameExist(korisnik.UserName))
                //    return this.StatusCode(StatusCodes.Status409Conflict, "UserName alredy exist!!!");
                kor.Name = korisnik.Name;
                kor.UserName = korisnik.UserName;
                kor.Gender = korisnik.Gender;
                kor.Phone = korisnik.Phone;
                kor.Password = korisnik.Password;
                kor.Degree = korisnik.Degree;
                kor.Address = korisnik.Address;
                kor.DepartmentId = korisnik.DepartmentId;
                kor.TitleId = korisnik.TitleId;
                kor.Specialization = korisnik.Specialization;
                kor.Email = korisnik.Email;
                kor.Birthday = korisnik.Birthday;
                kor.Description = korisnik.Description;
                kor.Image = korisnik.Image;
                kor.Education = korisnik.Education;
                kor.Experience = korisnik.Experience;
                kor.ModifierId = korisnik.ModifierId;
                kor.ModificationDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return Ok(kor);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsersExists(korisnik.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // PUT: api/Users/updateFullStaff
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPut("updateFullStaff")]
        public async Task<IActionResult> UpdateFullStaff([FromBody] User korisnik)
        {
            try
            {
                var kor = await _context.User.FindAsync(korisnik.Id);
                if (kor == null)
                    return NotFound();
                //if (UsersNameExist(korisnik.UserName))
                //    return this.StatusCode(StatusCodes.Status409Conflict, "UserName alredy exist!!!");
                kor.Name = korisnik.Name;
                kor.UserName = korisnik.UserName;
                kor.Gender = korisnik.Gender;
                kor.Phone = korisnik.Phone;
                kor.Password = korisnik.Password;
                kor.Degree = korisnik.Degree;
                kor.Address = korisnik.Address;
                kor.DepartmentId = korisnik.DepartmentId;
                kor.TitleId = korisnik.TitleId;
                kor.Specialization = korisnik.Specialization;
                kor.Email = korisnik.Email;
                kor.Birthday = korisnik.Birthday;
                kor.Description = korisnik.Description;
                kor.Image = korisnik.Image;
                kor.Education = korisnik.Education;
                kor.Experience = korisnik.Experience;
                kor.ModifierId = korisnik.ModifierId;
                kor.ModificationDate = DateTime.Now;
                kor.Doctor = korisnik.Doctor;
                kor.Admin = korisnik.Admin;
                kor.Active = korisnik.Active;

                await _context.SaveChangesAsync();
                return Ok(kor);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UsersExists(korisnik.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // POST: api/Users/createDoctor
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost("createDoctor")]
        public async Task<ActionResult> create([FromBody] User korisnik)
        {
            if (UsersNameExist(korisnik.UserName))
                return this.StatusCode(StatusCodes.Status409Conflict, "UserName alredy exist!!!");

            korisnik.Active = true;
            korisnik.Doctor = true;
            korisnik.CreationDate = DateTime.Now;
            _context.User.Add(korisnik);
            await _context.SaveChangesAsync();

            return Ok(korisnik);
        }

        // POST: api/Users/createStaff
        // To protect from overposting attacks, enable the specific properties you want to bind to, for
        // more details, see https://go.microsoft.com/fwlink/?linkid=2123754.
        [HttpPost("createStaff")]
        public async Task<ActionResult> createStaff([FromBody] User korisnik)
        {
            if (UsersNameExist(korisnik.UserName))
                return this.StatusCode(StatusCodes.Status409Conflict, "UserName alredy exist!!!");

            korisnik.Active = true;
            korisnik.CreationDate = DateTime.Now;
            _context.User.Add(korisnik);
            await _context.SaveChangesAsync();

            return Ok(korisnik);
        }

        // DELETE: api/Users/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<User>> DeleteUsers(int id)
        {
            var korisnici = await _context.User.FindAsync(id);
            if (korisnici == null)
            {
                return NotFound();
            }

            _context.User.Remove(korisnici);
            await _context.SaveChangesAsync();

            return Ok(true);
        }

        private bool UsersExists(int id)
        {
            return _context.User.Any(e => e.Id == id);
        }

        private bool UsersNameExist(string un)
        {
            return _context.User.Any(e => e.UserName == un);
        }
    }
}
