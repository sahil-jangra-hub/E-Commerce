using System.Data.SqlClient;
using E_commerce.Core;
using E_commerce.E_CommerceDTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CreateController : Controller
    {
        private readonly E_CommerceManagement _context;

        public CreateController(E_CommerceManagement context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostData(ECommerceData dto)
        {
            var entity = new ECommerceData
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Rating = dto.Rating,
                Location = dto.Location,
                Phone_Number = dto.Phone_Number
            };

            _context.ECommerceData.Add(entity);

            await _context.SaveChangesAsync();

            return Ok(entity);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ECommerceData>> GetData(int id)
        {
            var data = await _context.ECommerceData.FindAsync(id);
            if (data == null) return null;

            return data;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ECommerceData dto)
        {
            var entity = await _context.ECommerceData.FindAsync(id);

            if (entity == null)
                return NotFound();

            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.Price = dto.Price;
            entity.Rating = dto.Rating;
            entity.Location = dto.Location;
            entity.Phone_Number = dto.Phone_Number;

            await _context.SaveChangesAsync();

            return Ok(entity);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteDataById(int id)
        {
            var entity = await _context.ECommerceData.FindAsync(id);
            if (entity == null)
            {
                return NotFound();
            }

            _context.ECommerceData.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok($"{id} is deleted");
        }
    }
}
