using E_commerce.Dto_s;

namespace E_commerce.Interfaces
{
    public interface IHotelDetailRepository
    {
        Task<string> SaveHotelDetails(HotelDetailsDto hotelDetailsDto);
    }
}
