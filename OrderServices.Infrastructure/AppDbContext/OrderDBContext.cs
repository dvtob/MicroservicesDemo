using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace OrderService.Infrastructure.AppDbContext
{
    public class OrderDBContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public OrderDBContext(DbContextOptions<OrderDBContext> options, IConfiguration configuration)
            :base(options)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("ConnectionOrdersDB");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDBContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}