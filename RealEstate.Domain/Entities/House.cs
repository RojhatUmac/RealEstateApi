using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities
{
    public class House : BaseEntity
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Neighborhood { get; set; }
        public string FullAddress { get; set; }

        public int RoomCount { get; set; }
        public int SquareMeter { get; set; }
        public int BuildingAge { get; set; }

        public int UserId { get; set; } // Evi oluşturan kullanıcı
    }
}
