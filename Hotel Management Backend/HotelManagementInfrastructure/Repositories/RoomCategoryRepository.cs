using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using HotelManagementInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementInfrastructure.Repositories
{
    public class RoomCategoryRepository(HotelDbContext dbContext):IRoomCategoryRepository
    {
         public async Task<RoomCategory> CreateRoomCategoryAsync(RoomCategory entity)
        {
            dbContext.RoomCategories.Add(entity);
            await dbContext.SaveChangesAsync();
            return entity;


        }

        public async Task<IEnumerable<RoomCategory>> GetAllRoomsCategoryAsync()
        {
            return await dbContext.RoomCategories.ToListAsync();
        }
    
        public async Task<RoomCategory> GetRoomCategoryByIdAsync(int id)
        {
            return await dbContext.RoomCategories.FindAsync(id);
        }
  
        public async Task<RoomCategory> UpdateRoomCategoryAsync(int id, RoomCategory entity)
        {
            var roomCategory = await dbContext.RoomCategories.FirstOrDefaultAsync(x => x.Id == id);
            if (roomCategory is not null)
            {
                roomCategory.CategoryName = entity.CategoryName;
                roomCategory.Description = entity.Description;
                await dbContext.SaveChangesAsync();

                return roomCategory;
            }
            return entity;
        }
        public async Task<bool> DeleteRoomCategoryAsync(int id)
        {
            var roomCategory = await dbContext.RoomCategories.FindAsync(id);
            if (roomCategory is not null)
            {
                dbContext.RoomCategories.Remove(roomCategory);

                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

        
    }
}
