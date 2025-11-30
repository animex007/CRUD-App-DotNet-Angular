//using HotelRatingAPI.Data;
//using HotelRatingAPI.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace HotelRatingAPI.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class HotelsController : ControllerBase
//    {
//        private readonly AppDbContext _ctx;
//        public HotelsController(AppDbContext ctx)
//        {
//            _ctx = ctx;
//        }

//        // GET: api/hotels
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Hotel>>> GetAll()
//            => await _ctx.Hotels.Include(h => h.Rating).ToListAsync();

//        // POST: api/hotels
//        [HttpPost]
//        public async Task<ActionResult<Hotel>> Create(Hotel dto)
//        {
//            dto.CreatedOn = DateTime.UtcNow;
//            _ctx.Hotels.Add(dto);
//            await _ctx.SaveChangesAsync();
//            // return 201 + object with generated HotelId
//            return CreatedAtAction(nameof(GetAll), new { id = dto.HotelId }, dto);
//        }

//        // PUT: api/hotels/{id}
//        [HttpPut("{id}")]
//        public async Task<IActionResult> Update(int id, Hotel dto)
//        {
//            if (id != dto.HotelId)
//                return BadRequest("ID mismatch");

//            var entity = await _ctx.Hotels.FindAsync(id);
//            if (entity == null)
//                return NotFound();

//            entity.HotelName = dto.HotelName;
//            entity.ContactInfo = dto.ContactInfo;
//            entity.RatingId = dto.RatingId;
//            entity.ModifiedOn = DateTime.UtcNow;

//            await _ctx.SaveChangesAsync();
//            return NoContent();
//        }

//        // DELETE: api/hotels/{id}
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var entity = await _ctx.Hotels.FindAsync(id);
//            if (entity == null)
//                return NotFound();

//            _ctx.Hotels.Remove(entity);
//            await _ctx.SaveChangesAsync();
//            return NoContent();
//        }
//    }
//}




using HotelRatingAPI.Data;
using HotelRatingAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HotelRatingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HotelsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/hotels
        [HttpGet]
        public async Task<IActionResult> GetHotels()
        {
            var hotels = await _context.Hotels.Include(h => h.Rating).ToListAsync();
            return Ok(hotels);
        }

        // ✅ GET: api/hotels/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHotel(int id)
        {
            var hotel = await _context.Hotels.Include(h => h.Rating)
                                             .FirstOrDefaultAsync(h => h.HotelId == id);
            if (hotel == null)
                return NotFound();

            return Ok(hotel);
        }

        // ✅ POST: api/hotels
        [HttpPost]
        public async Task<IActionResult> PostHotel([FromBody] Hotel hotel)
        {
            if (hotel == null)
                return BadRequest("Hotel object is null");

            Console.WriteLine($"➡️ Received Hotel: Name={hotel.HotelName}, Contact={hotel.ContactInfo}, RatingId={hotel.RatingId}, CreatedOn={hotel.CreatedOn}");

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .SelectMany(ms => ms.Value.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new { message = "Invalid data", errors });
            }

            try
            {
                _context.Hotels.Add(hotel);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetHotel), new { id = hotel.HotelId }, hotel);
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 ERROR: " + ex.Message);
                return BadRequest(new { message = "Exception", error = ex.Message });
            }
        }

        // ✅ DELETE: api/hotels/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel == null)
                return NotFound();

            _context.Hotels.Remove(hotel);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
