using HotelManagementApplication.Query.Staff_Query;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementApplication.QueryHandler.Staff_QueryHandler
{
    public class GetStaffByPostQueryHandler(IStaffRepository staffRepository) : IRequestHandler<GetStaffByPostQuery, IEnumerable<Staff>>
    {
        public async Task<IEnumerable<Staff>> Handle(GetStaffByPostQuery request, CancellationToken cancellationToken)
        {
            return await staffRepository.GetStaffByPostAsync(request.post);
        }
    }
}
