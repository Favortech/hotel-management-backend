using HotelManagementApplication.Command;
using HotelManagementApplication.Query;
using HotelManagementDomain.Entities;
using HotelManagementInfrastructure.Data;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomCategoryController(IMediator mediator) : ControllerBase
    {
        [HttpPost("")]
    
        public async Task<IActionResult> CreateRoomCategoryAsync([FromBody] RoomCategory roomCategory)
        {
            var result = await mediator.Send(new CreateRoomCategoryCommand(roomCategory));
            return Ok(result);
        }

   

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


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await mediator.Send(new GetRoomCategoryByIdQuery(id));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoomCategoryAsync()
        {
            var result = await mediator.Send(new GetAllRoomCategoryQuery());
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomCategoryAsync([FromRoute] int id, [FromBody] RoomCategory roomCategory)
        {
            await mediator.Send(new UpdateRoomCategoryCommand(id, roomCategory));
            return NoContent();
        }
   

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRoomCategoryAsync(int id)
        {
            await mediator.Send(new DeleteRoomCategoryCommand(id));
            return NoContent();
        }
    }

}






