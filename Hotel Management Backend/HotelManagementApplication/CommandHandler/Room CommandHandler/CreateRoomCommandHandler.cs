using HotelManagementApplication.Command;
using HotelManagementDomain.Entities;
using HotelManagementDomain.Interfaces;
using MediatR;

namespace HotelManagementApplication.CommandHandler
{

    public class CreateRoomCommandHandler(IRoomRepository roomRepository)
        : IRequestHandler<CreateRoomCommand, Room>
    {
        

        public async Task<Room> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
        {
            // Create a new room entity from the request
            var room = new Room
            {
                RoomNumber = request.room.RoomNumber,
                
                RoomFloor = request.room.RoomFloor,
                Category = request.room.Category,
                Capacity = request.room.Capacity,
                Price = request.room.Price,
                IsAvailable = request.room.IsAvailable,
                Description = request.room.Description,
                Amenities = request.room.Amenities
            };

            // Call the repository to create the room
            return await roomRepository.CreateRoomAsync(room);
        }
    }

    //{
    //    var roomCategory = await _context.RoomCategories
    //        .FirstOrDefaultAsync(rc => rc.Name == request.RoomDto.RoomCategoryName, cancellationToken);

    //    if (roomCategory == null)
    //    {
    //        throw new NotFoundException("Room category not found");
    //    }

    //    var room = new Room
    //    {
    //        Name = request.RoomDto.Name,
    //        RoomCategoryId = roomCategory.Id
    //    };

    //    foreach (var amenityDto in request.RoomDto.Amenities)
    //    {
    //        var amenity = new Amenity
    //        {
    //            Name = amenityDto.Name,
    //            Quantity = amenityDto.Quantity,
    //            Room = room
    //        };
    //        room.Amenities.Add(amenity);
    //    }

    //    _context.Rooms.Add(room);
    //    await _context.SaveChangesAsync(cancellationToken);

    //    return room.Id;
    //}
}
