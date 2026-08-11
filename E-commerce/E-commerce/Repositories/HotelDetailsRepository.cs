using System.Data;
using E_commerce.Dto_s;
using E_commerce.Interfaces;
using Microsoft.Data.SqlClient;

namespace E_commerce.Repositories
{
    public class HotelDetailsRepository: IHotelDetailRepository
    {
        private readonly string _connectionString;

        public HotelDetailsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string not found.");
        }

        public async Task<string> SaveHotelDetails(HotelDetailsDto hotelDetailsDto)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("sp_SaveHotelDetails", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@HotelId", SqlDbType.NVarChar, 20)
            {
                Value = hotelDetailsDto.Id
            });

            command.Parameters.Add(new SqlParameter("@HotelName", SqlDbType.NVarChar, 100)
            {
                Value = hotelDetailsDto.Name
            });
            command.Parameters.Add(new SqlParameter("@HotelAddress", SqlDbType.NVarChar, 200)
            {
                Value = hotelDetailsDto.Address
            });
            command.Parameters.Add(new SqlParameter("@HotelDiscription", SqlDbType.NVarChar, 500)
            {
                Value = hotelDetailsDto.Discription
            });
            command.Parameters.Add(new SqlParameter("@HotelLocation", SqlDbType.NVarChar, 100)
            {
                Value = hotelDetailsDto.Location
            });
            command.Parameters.Add(new SqlParameter("@HotelImage", SqlDbType.NVarChar, 500)
            {
                Value = hotelDetailsDto.JsonImage
            });
            command.Parameters.Add(new SqlParameter("@HotelPhoneNumber", SqlDbType.NVarChar, 12)
            {
                Value = hotelDetailsDto.Phone_Number
            });

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            var newHotelId = result?.ToString();


            if (newHotelId == "-1")
            {
                return "A hotel with this name and address already exists.";
            }

            return result?.ToString();
        }
    }
}
