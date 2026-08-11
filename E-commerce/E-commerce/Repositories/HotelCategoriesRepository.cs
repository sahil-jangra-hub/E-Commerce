using System.Data;
using System.Text.Json;
using E_commerce.Dto_s;
using E_commerce.Interfaces;
using Microsoft.Data.SqlClient;

namespace E_commerce.Repositories
{
    public class HotelCategoriesRepository: IHotelCategoriesRepository
    {
        public readonly string _connectionString;

        public HotelCategoriesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string not found.");
        }

        public async Task<string> SaveHotelCategories(HotelCategoriesDto hotelCategoriesDto)
        {
            var amenitiesList = hotelCategoriesDto?.Amenities ?? Array.Empty<string>();
            var amenitiesJson = JsonSerializer.Serialize(amenitiesList);
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_SaveHotelCategories", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@CategoryID", SqlDbType.NVarChar, 20)
            {
                Value = hotelCategoriesDto.Id
            });
            command.Parameters.Add(new SqlParameter("@RoomCategory", SqlDbType.NVarChar, 100)
            {
                Value = hotelCategoriesDto.RoomCategory
            });
            command.Parameters.Add(new SqlParameter("@BedType", SqlDbType.NVarChar, 100)
            {
                Value = hotelCategoriesDto.BedType
            });
            command.Parameters.Add(new SqlParameter("@Price", SqlDbType.Int)
            {
                Value = hotelCategoriesDto.Price
            });
            command.Parameters.Add(new SqlParameter("@Amenities", SqlDbType.NVarChar, -1)
            {
                Value = amenitiesJson
            });
            command.Parameters.Add(new SqlParameter("@HotelId", SqlDbType.NVarChar, 20)
            {
                Value = hotelCategoriesDto.HotelId
            });
            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            var newCategoryId = result?.ToString();
            if (newCategoryId == "-1")
            {
                throw new Exception("Failed to save hotel category.");
            }
            return newCategoryId;
        }
    }
}
