using LuaClaims.Model.DataModel;
using Microsoft.EntityFrameworkCore;

namespace LuaClaims.Data
{
    public class DbInitializer
    {
        private readonly AppDbContext _context;

        public DbInitializer(AppDbContext context)
        {
            _context = context;
        }

        public async Task Initialize()
        {
            try
            {
                // Применить миграции, если база данных еще не существует
                if (_context.Database.GetPendingMigrations().Any())
                {
                    await _context.Database.MigrateAsync();
                }
            }
            catch (Exception)
            {

                throw;
            }

            if (!_context.Orders.Any())
            {
                _context.Orders.AddRange(
                    new Order { OrderNumber = "0123456", Article = "AAqwerty"},
                    new Order { OrderNumber = "01234562", Article = "AAqwerty2" }

                );

                await _context.SaveChangesAsync();
            }
        }

    }
}
