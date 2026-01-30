using Microsoft.EntityFrameworkCore;
using Prakrishta.Data.Query.Abstractions;

namespace Prakrishta.Data.Query.Test
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }

    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }

    public class GetUsersQueryObject : PaginatedQueryObject<User>
    {
        public GetUsersQueryObject(bool onlyActive = false)
        {
            if (onlyActive)
                Criteria = u => u.IsActive;
        }
    }
}
