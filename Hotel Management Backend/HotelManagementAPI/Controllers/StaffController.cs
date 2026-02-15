using HotelManagementApplication.Command;
using HotelManagementApplication.Command.Staff_Command;
using HotelManagementApplication.Query;
using HotelManagementApplication.Query.Staff_Query;
using HotelManagementDomain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController(IMediator mediator): ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateStaffAsync([FromBody] Staff staff)
        {
            if (staff == null) {
                return BadRequest();
            }
            var result =  await mediator.Send(new CreateStaffCommand(staff));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStaffByIdAsync(int id)
        {

            var result = await mediator.Send(new GetStaffByIdQuery(id));
            return Ok(result);
        }

        [HttpGet("bypost/{post}")]
        public async Task<IActionResult> GetStaffBrPostAsync(string post)
        {
            var result = await mediator.Send(new GetStaffByPostQuery(post));
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStaffAsync()
        {
            var result = await mediator.Send(new getStaffQuery());
            return Ok(result);
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStaffAsync([FromRoute] int id, [FromBody] Staff staff)
        {
            await mediator.Send(new UpdateStaffCommand(id, staff));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStaffAsync([FromRoute] int id)
        {

            await mediator.Send(new DeleteStaffCommand(id));
            return NoContent();
        }

    }
}
