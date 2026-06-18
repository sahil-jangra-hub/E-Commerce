

using E_commerce.E_CommerceDTO;
using Microsoft.EntityFrameworkCore;

namespace E_commerce.Core
{
    public class E_CommerceManagement : DbContext
    {
        public E_CommerceManagement(DbContextOptions<E_CommerceManagement> options) : base(options) { }
        public DbSet<ECommerceData> ECommerceData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ECommerceData>()
                .ToTable("ECommerceData");

            modelBuilder.Entity<ECommerceData>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);
        }
    }

}
