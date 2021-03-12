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
    public class RoomsController : Controller
    {
        private readonly SmartDocContext _context;

        public RoomsController(SmartDocContext context)
        {
            _context = context;
        }

        // GET: api/Rooms/1
        [HttpGet("{companyId}")]
        public async Task<ActionResult> GetRooms(int companyId)
        {
            var rooms = from a in _context.Rooms
                        join b in _context.RoomType on a.RoomType equals b.Code into ab
                        from b in ab.DefaultIfEmpty()
                        where a.CompanyId == companyId
                        select new
                        {
                            a.Id,
                            a.CompanyId,
                            a.RoomType,
                            roomTypeBS = b.TypeBs,
                            roomTypeEN = b.TypeEn,
                            a.RoomNumber,
                            a.Floor,
                            a.Capacity,
                            a.Available,
                            a.Phone,
                            a.Description
                        };
            return Ok(await rooms.ToListAsync());
        }

        // POST: api/Rooms/createRoom
        [HttpPost("createRoom")]
        public async Task<ActionResult> createRoom([FromBody] Rooms room)
        {
            room.CreationDate = DateTime.Now;
            room.Available = true;
            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return Ok(room);
        }

        // PUT: api/Rooms/updateRoom
        [HttpPut("updateRoom/{id}")]
        public async Task<IActionResult> updateRoom([FromBody] Rooms room, int id)
        {
            try
            {
                var pat = await _context.Rooms.FindAsync(id);
                if (pat == null)
                    return NotFound();

                pat.RoomType = room.RoomType;
                pat.RoomNumber = room.RoomNumber;
                pat.Phone = room.Phone;
                pat.Floor = room.Floor;
                pat.Capacity = room.Capacity;
                //pat.Available = room.Available;
                pat.Description = room.Description;
                pat.ModifierId = room.ModifierId;
                pat.ModificationDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return Ok(pat);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Exists(room.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // DELETE: api/Rooms/delete/5
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<User>> DeleteRooms(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return Ok(true);
        }

        private bool Exists(int id)
        {
            return _context.Rooms.Any(e => e.Id == id);
        }
    }
}
