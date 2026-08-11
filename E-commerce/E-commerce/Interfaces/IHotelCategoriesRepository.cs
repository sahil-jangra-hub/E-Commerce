using E_commerce.Dto_s;

namespace E_commerce.Interfaces
{
    public interface IHotelCategoriesRepository
    {
        Task<string> SaveHotelCategories(HotelCategoriesDto hotelCategoriesDto);
    }
}
