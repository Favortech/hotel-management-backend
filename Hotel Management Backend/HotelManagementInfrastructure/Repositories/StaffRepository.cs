using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using HotelManagementInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementInfrastructure.Repositories
{
    public class StaffRepository(HotelDbContext dbContext) : IStaffRepository
    {
       

        public async Task<Staff> CreateStaffAsync(Staff entity)
        {
            await dbContext.Staffs.AddAsync(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }
        public async Task<Staff> GetStaffByIdAsync(int id)
        {
            return await dbContext.Staffs.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<IEnumerable<Staff>> GetAllStaffAsync()
        {
            return await dbContext.Staffs.ToListAsync();
        }

        public async Task<IEnumerable<Staff>> GetStaffByPostAsync(string post)
        {
            return await dbContext.Staffs.Where(r => r.Post == post).ToListAsync();

        }

        public async Task<Staff> UpdateStaffAsync(int id, Staff entity)
        {
            var staff = await dbContext.Staffs.FirstOrDefaultAsync(x => x.Id == id);
            if (staff is not null)
            {
                staff.Name = entity.Name;
                staff.PhoneNumber = entity.PhoneNumber;
                staff.EmailAddress = entity.EmailAddress;
                staff.Post = entity.Post;
                staff.Age = entity.Age;
                await dbContext.SaveChangesAsync();

                return staff;
            }
            return entity;
        }

        public async Task<bool> DeleteStaffAsync(int id)
        {
            var staff = await dbContext.Staffs.FirstOrDefaultAsync(x => x.Id == id);
            if (staff != null)
            {
                dbContext.Staffs.Remove(staff);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

    
    }
}
