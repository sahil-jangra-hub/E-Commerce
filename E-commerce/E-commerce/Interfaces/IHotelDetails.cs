using E_commerce.Dto_s;

namespace E_commerce.Interfaces
{
    public interface IHotelDetails
    {
        public Task<string> SaveHotelDetails(HotelDetailsDto hotelDetailsDto);
    }
}
