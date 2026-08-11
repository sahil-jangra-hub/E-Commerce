using E_commerce.Dto_s;
using E_commerce.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace E_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelController : ControllerBase
    {
        public readonly IHotelDetails hotelDetails;
        public HotelController(IHotelDetails hotelDetails)
        {
            this.hotelDetails = hotelDetails;
        }

        [HttpPost]
        public async Task<IActionResult> SaveHotelDetails(HotelDetailsDto hotelDetailsDto)
        {
            try
            {
                hotelDetailsDto.Id = Guid.NewGuid().ToString();
                var result = await this.hotelDetails.SaveHotelDetails(hotelDetailsDto);

                if (string.IsNullOrEmpty(result))
                {
                    return BadRequest("Failed to save hotel details.");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while saving hotel details.");
            }
        }
    }
}
