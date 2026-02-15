using HotelManagementApplication.Command;
using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController(IMediator mediator) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> CreateRoomAsync([FromBody] Room room)
        {
            
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await mediator.Send(new CreateRoomCommand(room));
            return Ok(result);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
        //{
        //    var result = await _mediator.Send(command);
        //    return CreatedAtAction(nameof(GetRoom), new { id = result }, result);
        //}

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomByIdAsync(int id)
        {
            var room = await mediator.Send(new GetRoomByIdQuery(id));
            if (room == null)
            {
                return NotFound();
            }
            return Ok(room);
        }
        

        [HttpGet("bycategory/{category}")]
        public async Task<IActionResult> GetRoomsByCategoryAsync(string category)
        {
            var result =  await mediator.Send(new GetRoomByCategoryQuery (category));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoomsAsync()
        {
            var result = await mediator.Send(new GetAllRoomsQuery());
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetBookedRoomsAsync()
        {
            var result = await mediator.Send(new GetBookedRoomsQuery());
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomAsync([FromRoute] int id, [FromBody] Room room)
        {
            await mediator.Send(new UpdateRoomCommand(id, room));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomAsync([FromRoute] int id)
        {
          await mediator.Send(new DeleteRoomCommand(id));
            return NoContent();
        }
      
    }
}




//[HttpGet]
//public async Task<ActionResult<IEnumerable<RoomCategory>>> GetCategories()
//{
//    return await _context.RoomCategories.ToListAsync();
//}

//[HttpPost]
//public async Task<ActionResult<RoomCategory>> PostCategory(RoomCategory category)
//{
//    _context.RoomCategories.Add(category);
//    await _context.SaveChangesAsync();
//    return CreatedAtAction("GetCategories", new { id = category.Id }, category);
//}

//[HttpDelete("{id}")]
//public async Task<IActionResult> DeleteCategory(int id)
//{
//    var category = await _context.RoomCategories.FindAsync(id);
//    if (category == null) return NotFound();

//    _context.RoomCategories.Remove(category);
//    await _context.SaveChangesAsync();
//    return NoContent();
//}


//[HttpGet]
//public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
//{
//    return await _context.Rooms.Include(r => r.RoomCategory).ToListAsync();
//}

//[HttpPost]
//public async Task<ActionResult<Room>> PostRoom(Room room)
//{
//    _context.Rooms.Add(room);
//    await _context.SaveChangesAsync();
//    return CreatedAtAction("GetRooms", new { id = room.Id }, room);
//}

//[HttpDelete("{id}")]
//public async Task<IActionResult> DeleteRoom(int id)
//{
//    var room = await _context.Rooms.FindAsync(id);
//    if (room == null) return NotFound();

//    _context.Rooms.Remove(room);
//    await _context.SaveChangesAsync();
//    return NoContent();
//}
