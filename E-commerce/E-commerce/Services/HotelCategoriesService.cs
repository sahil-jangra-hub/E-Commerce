using E_commerce.Dto_s;
using E_commerce.Interfaces;

namespace E_commerce.Services
{
    public class HotelCategoriesService: IHotelCategories
    {
        public readonly IHotelCategoriesRepository _hotelCategoriesRepository;

        public HotelCategoriesService(IHotelCategoriesRepository hotelCategoriesRepository)
        {
            _hotelCategoriesRepository = hotelCategoriesRepository;
        }
        public async Task<string> SaveHotelCategories(HotelCategoriesDto hotelCategoriesDto)
        {
            return await _hotelCategoriesRepository.SaveHotelCategories(hotelCategoriesDto);
        }
    }
}
