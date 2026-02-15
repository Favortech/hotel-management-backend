using HotelManagementDomain.Entities;
using MediatR;

namespace HotelManagementApplication.Query.Staff_Query
{
    public record GetStaffByPostQuery(string post):IRequest<IEnumerable<Staff>>
    {
    }
}
