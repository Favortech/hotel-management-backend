using HotelManagementDomain.Entities;

namespace HotelManagementDomain.Interfaces
{
    public interface IRoomCategoryRepository
    {
        Task<RoomCategory> CreateRoomCategoryAsync(RoomCategory entity);
        Task<bool> DeleteRoomCategoryAsync(int id);
        Task<IEnumerable<RoomCategory>> GetAllRoomsCategoryAsync();
        Task<RoomCategory> GetRoomCategoryByIdAsync(int id);
        Task<RoomCategory> UpdateRoomCategoryAsync(int id, RoomCategory entity);
    }
}
