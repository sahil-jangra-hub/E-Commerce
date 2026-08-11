using E_commerce.Dto_s;

namespace E_commerce.Interfaces
{
    public interface IHotelCategories
    {
        public Task<string> SaveHotelCategories(HotelCategoriesDto hotelCategoriesDto);
    }
}
