namespace HotelManagementDomain.Entities
{
    public class Room
    {

        public int Id { get; set; }

        public string RoomNumber { get; set; } = null!;
        public string RoomFloor { get; set; } = null!;
        //  public int CategoryId { get; set; }
        // public RoomCategory RoomCategory { get; set; }
        public string Category { get; set; } = null!;
     
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public string? IsAvailable { get; set; }
        public string Description { get; set; } = null!;
        //public List<string> ImagePaths { get; set; } = new List<string>();
        public List<Amenity> Amenities { get; set; } = null!;



    }
}
//        public Room(int id, string roomNumber, string description, RoomCategory category, decimal price, bool isAvailable)
//        {
//            Id = id;
//            Price = price;
//            RoomNumber = roomNumber;
//            Description = description;
//            Category = category;
//            IsAvailable = isAvailable;
//            Amenities = new List<Amenity>();
//        }

//        public void AddAmenity(Amenity amenity)
//        {
//            Amenities.Add(amenity);
//        }

//        public void RemoveAmenity(Amenity amenity)
//        {
//            Amenities.Remove(amenity);
//        }

