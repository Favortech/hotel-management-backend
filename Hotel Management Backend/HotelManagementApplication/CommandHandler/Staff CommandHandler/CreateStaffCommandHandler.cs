using HotelManagementApplication.Command.Staff_Command;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.CommandHandler.Staff_CommandHandler
{
    public class CreateStaffCommandHandler(IStaffRepository staffRepository) : IRequestHandler<CreateStaffCommand, Staff>
    {
        public async Task<Staff> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
        {
            //return await staffRepository.CreateStaffAsync(request.staff);
            // Validate the request
            if (request.staff == null)
            {
                throw new ArgumentException("Staff object is required", nameof(request.staff));
            }

           
            // Check if the staff member already exists
            var existingStaff = await staffRepository.GetStaffByIdAsync(request.staff.Id);
            if (existingStaff != null)
            {
                throw new InvalidOperationException("Staff member already exists");
            }

            // Create the staff member
            // var staff = new Staff(request.staff.Name, request.staff.Age, request.staff.EmailAddress,request.staff.Post,request.staff.PhoneNumber, request.staff.HiringDate);
            var staff = await staffRepository.CreateStaffAsync(request.staff);

            // Return the created staff member
            return staff;
        }

    }
}

