using E_commerce.Dto_s;
using E_commerce.Interfaces;

namespace E_commerce.Services
{
    public class HotelDetailsService: IHotelDetails
    {
        private readonly IHotelDetailRepository _hotelDetailRepository;
        public HotelDetailsService(IHotelDetailRepository hotelDetailRepository)
        {
            _hotelDetailRepository = hotelDetailRepository;
        }   
        public async Task<string> SaveHotelDetails(HotelDetailsDto hotelDetailsDto)
        {
            return await _hotelDetailRepository.SaveHotelDetails(hotelDetailsDto);
        }
    }
}
