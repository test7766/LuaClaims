using Google.Apis.Bigquery.v2.Data;
using LuaClaims.Model.DataModel;
using Microsoft.EntityFrameworkCore;


namespace LuaClaims.Data
{
  public  class AppDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<ColumnTemplate> ColumnTemplates { get; set; }
        public DbSet<Mailsign> Mailsigns { get; set; }
        public DbSet<UserMailList> UserMailLists { get; set; }




        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}


        // Отслеживания сохранения
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries()
                    .Where(e => e.Entity is Order && e.State == EntityState.Added );
                        //  (e.State == EntityState.Added || e.State == EntityState.Modified));
       
                foreach (var entry in entries)
                {
                    ((Order)entry.Entity).UpdateRecordDate = DateTime.Now;
                }   
            return base.SaveChangesAsync(cancellationToken);
        }

        //индекс для дати создания данных (виборка по последним данним)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Создаем индекс для ускорения выборки по дате обновления
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.UpdateRecordDate)
                .HasDatabaseName("IX_Orders_UpdateRecordDate");
        }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.LogTo(Console.WriteLine); // Выведет SQL запрос в консоль отладки
        }

    }
}
