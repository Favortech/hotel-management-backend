using HotelManagementApplication.Command.Staff_Command;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.CommandHandler.Staff_CommandHandler
{
    public class DeleteStaffCommandHandler(IStaffRepository staffRepository) : IRequestHandler<DeleteStaffCommand, bool>
    {
        public async Task<bool> Handle(DeleteStaffCommand request, CancellationToken cancellationToken)
        {
            var existingStaff = await staffRepository.GetStaffByIdAsync(request.id);
            if (existingStaff == null)
            {
                throw new InvalidOperationException("Staff member already exists");
            }

            //// Check if staff member has any active bookings
            //if (await staffRepository.HasActiveBookingsAsync(id))
            //{
            //    return Conflict("Staff member has active bookings and cannot be deleted.");
            //}

            //await _staffRepository.DeleteAsync(id);
            //return Ok("Staff member deleted successfully.");
            return await staffRepository.DeleteStaffAsync(request.id);
        }
    }
}
