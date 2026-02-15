using HotelManagementDomain.Entities;
using MediatR;

namespace HotelManagementApplication.Command.Staff_Command
{
    public  record UpdateStaffCommand(int id, Staff staff) :IRequest<Staff>
    {
    }
}
