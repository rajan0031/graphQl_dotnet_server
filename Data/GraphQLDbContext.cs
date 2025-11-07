using Microsoft.EntityFrameworkCore;
using GraphQlProject.Models;

namespace GraphQlProject.Data
{
    public class GraphQLDbContext : DbContext
    {
        public GraphQLDbContext(DbContextOptions<GraphQLDbContext> options)
            : base(options)
        {
        }

        public DbSet<Menu> Menus { get; set; }
    }
}
 