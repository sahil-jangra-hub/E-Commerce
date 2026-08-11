using E_commerce.Dto_s;
using E_commerce.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelCategoriesController : Controller
    {
        public readonly IHotelCategories _hotelCategoriesService;
        public HotelCategoriesController(IHotelCategories hotelCategoriesService)
        {
            _hotelCategoriesService = hotelCategoriesService;
        }
        [HttpPost]
        public async Task<IActionResult> SaveHotelCategories(HotelCategoriesDto hotelCategoriesDto)
        {
            try
            {
                hotelCategoriesDto.Id = Guid.NewGuid().ToString();
                var result = await _hotelCategoriesService.SaveHotelCategories(hotelCategoriesDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while saving hotel categories.");
            }
        }
    }
}
