using HotelManagementDomain.Entities;

namespace HotelManagementDomain.Interfaces
{
    public interface IRoomRepository
    {
        Task<IEnumerable<Room>> GetAllRoomsAsync();
        Task<Room> GetRoomByIdAsync(int id);
        Task<IEnumerable<Room>> GetRoomByCategoryAsync(string category);
        Task<Room> CreateRoomAsync(Room entity);
        Task<Room> UpdateRoomAsync(int id, Room entity);
        Task<bool> DeleteRoomAsync(int id);
    }
}
