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
    public class GetStaffQueryHandler(IStaffRepository staffRepository) : IRequestHandler<getStaffQuery, IEnumerable<Staff>>
    {
        public async Task<IEnumerable<Staff>> Handle(getStaffQuery request, CancellationToken cancellationToken)
        {
            return await staffRepository.GetAllStaffAsync();
        }
    }
}
