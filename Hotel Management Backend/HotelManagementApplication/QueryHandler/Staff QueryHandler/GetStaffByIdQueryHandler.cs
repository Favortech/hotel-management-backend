using HotelManagementApplication.Query.Staff_Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.QueryHandler.Staff_QueryHandler
{
    public class GetStaffByIdQueryHandler(IStaffRepository staffRepository) : IRequestHandler<GetStaffByIdQuery, Staff>
    {
        public async Task<Staff> Handle(GetStaffByIdQuery request, CancellationToken cancellationToken)
        {
            return await staffRepository.GetStaffByIdAsync(request.id);
        }
    }
}
