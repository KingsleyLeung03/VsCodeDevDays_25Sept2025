using Microsoft.EntityFrameworkCore;

namespace api;

public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }

    public DbSet<TodoItem> Todos { get; set; }
}