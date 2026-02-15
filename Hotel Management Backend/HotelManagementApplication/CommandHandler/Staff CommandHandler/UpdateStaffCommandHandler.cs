using HotelManagementApplication.Command.Staff_Command;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.CommandHandler.Staff_CommandHandler
{
    public class UpdateStaffCommandHandler(IStaffRepository staffRepository) : IRequestHandler<UpdateStaffCommand, Staff>
    {
        public async Task<Staff> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
        {
            var staff = await staffRepository.GetStaffByIdAsync(request.staff.Id);
            if (staff == null)
            {
                throw new InvalidOperationException("Staff member not found.");
            }
         
            return await staffRepository.UpdateStaffAsync(request.id, request.staff);
        }
        
       
        }
    
}
