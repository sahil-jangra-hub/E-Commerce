namespace E_commerce.Dto_s
{
    public class HotelCategoriesDto
    {
        public string Id { get; set; }
        public string RoomCategory { get; set; }
        public string BedType { get; set; }
        public int Price { get; set; }
        public string[] Amenities { get; set; }
        public string HotelId { get; set;  }
    }
}
