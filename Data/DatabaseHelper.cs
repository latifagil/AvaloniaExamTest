using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeAvalonia.Data
{
    internal class DatabaseHelper
    {
        public static string ConnectionString { get; } = "Host=localhost;Port=7777;Database=restaurant_db;Username=postgres;Password=1231;";
    }
}
