using Microsoft.EntityFrameworkCore;

namespace HotellerieX.Models.HotellerieModel
{
    public class HotellerieDbContext : DbContext
    {
        public HotellerieDbContext(DbContextOptions<HotellerieDbContext> options) : base(options)
        {
        }

        public virtual DbSet<Hotel> Hotels { get; set; }
        // Added later in step V.5:
         public virtual DbSet<Appreciation> Appreciations { get; set; }
    }
}