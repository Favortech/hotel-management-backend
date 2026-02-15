namespace HotelManagementDomain.Entities
{
    public class RoomCategory
    {
        public int Id { get; set; }
        public required string CategoryName { get; set; }
        public string? Description { get; set; }
        public List<string>? Features { get; set; }


        //    public RoomCategory(int id, string categoryName, string description)
        //    {
        //    Id = id;
        //    CategoryName = categoryName;
        //        Description = description;
        //        Features = new List<Feature>();
        //    }

        //    public void AddFeature(Feature feature)
        //    {
        //        Features.Add(feature);
        //    }

        //    public void RemoveFeature(Feature feature)
        //    {
        //        Features.Remove(feature);
        //    }
        }
    }

