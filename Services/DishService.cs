using CafeAvalonia.Data;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAvalonia.Services
{
    public class DishService
    {
        private const string ConnectionString = "Host=localhost;Database=restaurant_db;Username=postgres;Password=1231";

        public async Task<List<Dish>> GetDishesAsync()
        {
            var dishes = new List<Dish>();

            using var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand("SELECT id, name, price, description FROM dishes WHERE is_available = true", conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                dishes.Add(new Dish
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2),
                    Description = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    ImageUrl = "https://i.pinimg.com/736x/c4/52/9a/c4529a0a1d43d14744e307257c0df8b7.jpg"
                });
            }

            return dishes;
        }
    }
}