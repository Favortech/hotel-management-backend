using HotelManagementDomain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.Command.Staff_Command
{
    public  record DeleteStaffCommand(int id) : IRequest<bool>
    {
    }
}
