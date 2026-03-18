using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Models
{
    public class FoodDeliveryContext:DbContext
    {
        public FoodDeliveryContext(DbContextOptions<FoodDeliveryContext> op) : base(op)
        {

        }

        public DbSet <Category> categories{ get; set; }
        public DbSet <Product> products { get; set; }

        public DbSet <CustomerType> customers { get; set; }

    }
}
