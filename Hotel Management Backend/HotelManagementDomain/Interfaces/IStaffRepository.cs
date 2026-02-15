using HotelManagementDomain.Entities;

namespace HotelManagementDomain.Interfaces
{
    public interface IStaffRepository
    {
        Task<Staff> CreateStaffAsync(Staff entity);
        Task<bool> DeleteStaffAsync(int id);
        Task<IEnumerable<Staff>> GetAllStaffAsync();
        Task<Staff> GetStaffByIdAsync(int id);
        Task<IEnumerable<Staff>> GetStaffByPostAsync(string post);
        Task<Staff> UpdateStaffAsync(int id, Staff entity);
       
    }
}
