using HotelManagementDomain.Entities;
using MediatR;

namespace HotelManagementApplication.Command.Staff_Command
{
    public  record CreateStaffCommand(Staff staff) : IRequest<Staff>
    {
    }
}
