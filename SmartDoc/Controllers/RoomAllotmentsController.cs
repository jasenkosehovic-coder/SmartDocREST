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
    public class RoomAllotmentsController : Controller
    {
        private readonly SmartDocContext _context;

        public RoomAllotmentsController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/RoomAllotments/1?startDate=dd.MM.yyyy&endDate=dd.MM.yyyy
        [HttpGet("{companyId}")]
        public async Task<ActionResult> GetRoomAllotments(int companyId)//, [FromQuery]DateTime startDate, [FromQuery]DateTime? endDate)
        {
            var rooms = from c in _context.RoomAllotment
                        join d in _context.Patients on c.PatientId equals d.Id into cd
                        from d in cd.DefaultIfEmpty()
                        join a in _context.Rooms on c.RoomId equals a.Id into ac
                        from a in ac.DefaultIfEmpty()
                        join b in _context.RoomType on a.RoomType equals b.Code into ab
                        from b in ab.DefaultIfEmpty()
                        where c.CompanyId == companyId
                        select new
                        {
                            c.Id,
                            c.CompanyId,
                            patient = d,
                            room = new { id = a.Id, roomNumber = a.RoomNumber, type = b },
                            c.AdmitDate,
                            c.DischargeDate
                        };
            return Ok(await rooms.ToListAsync());
        }

        // DELETE: api/RoomAllotments/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<User>> DeleteRoomAllotments(int id)
        {
            var room = await _context.RoomAllotment.FindAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            _context.RoomAllotment.Remove(room);
            await _context.SaveChangesAsync();

            return Ok(true);
        }
    }
}
