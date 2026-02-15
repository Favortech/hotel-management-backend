using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using HotelManagementInfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace HotelManagementInfrastructure.Repositories
{
    public class RoomRepository(HotelDbContext dbContext) : IRoomRepository
    {
        public async Task<IEnumerable<Room>> GetAllRoomsAsync()
        {
            return await dbContext.Rooms.Include(r => r.Amenities).ToListAsync();
        }
        public async Task<Room> GetRoomByIdAsync(int id)
        {
            return await dbContext.Rooms.Include(r => r.Amenities).FirstOrDefaultAsync(r => r.Id == id);
        }


        public async Task<Room> CreateRoomAsync(Room entity)
        {

           await dbContext.Rooms.AddAsync(entity);
            await dbContext.SaveChangesAsync();
            return entity;


        }
        public async Task<Room> UpdateRoomAsync(int id, Room entity)
        {
            var room = await dbContext.Rooms.FirstOrDefaultAsync(x => x.Id == id);
            if (room is not null)
            {
                room.RoomNumber = entity.RoomNumber;
                room.RoomFloor = entity.RoomFloor;
                room.Description = entity.Description;
                room.Category = entity.Category;
                room.Capacity = entity.Capacity;
                room.Amenities = entity.Amenities;
                room.Price = entity.Price;
                room.IsAvailable = entity.IsAvailable;
                await dbContext.SaveChangesAsync();

                return room;
            }
            return entity;
        }
        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await dbContext.Rooms.FirstOrDefaultAsync(x => x.Id == id);
            if (room != null)
            {
                dbContext.Rooms.Remove(room);
                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }

      
        public async Task<IEnumerable<Room>> GetRoomByCategoryAsync(string category)
        {
            return await dbContext.Rooms
                .Include(r => r.Amenities)
                .Where(r => r.Category == category) 
                .ToListAsync();
        }
    }
}
