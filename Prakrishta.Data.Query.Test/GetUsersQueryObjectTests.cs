using Microsoft.EntityFrameworkCore;
using Prakrishta.Data.Query.Builders;

namespace Prakrishta.Data.Query.Test
{
    public class GetUsersQueryObjectTests
    {
        private static AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite("Filename=:memory:")
                .Options;

            var db = new AppDbContext(options);
            db.Database.OpenConnection();
            db.Database.EnsureCreated();
            return db;
        }

        [Fact]
        public async Task ApplyCriteria_FiltersActiveUsers()
        {
            using var db = CreateDbContext();
            db.Users.AddRange(
                new User { Id =1, FirstName = "Alice", LastName = "John", IsActive = true },
                new User { Id= 2, FirstName = "Bob", LastName = "Michelle", IsActive = false }
            );
            db.SaveChanges();

            var qo = new GetUsersQueryObject(onlyActive: true);
            var executor = new QueryExecutor(db);

            var result = await executor.ExecuteAsync<User, IReadOnlyList<User>>(qo, CancellationToken.None);

            Assert.Single(result);
            Assert.Equal("Alice", result[0].FirstName);
        }

        [Fact]
        public async Task ApplyPagination_ReturnsCorrectPage()
        {
            using var db = CreateDbContext();
            for (int i = 1; i <= 30; i++)
            {
                db.Users.Add(new User { Id = i, FirstName = $"User{i}", LastName = $"LastName{i}" });
            }
            db.SaveChanges();

            var qo = new GetUsersQueryObject();
            qo.SetPagination(pageNumber: 2, pageSize: 10); // second page

            var executor = new QueryExecutor(db);
            var result = await executor.ExecuteAsync<User, IReadOnlyList<User>>(qo, CancellationToken.None);

            var orderedResult = result.OrderBy(x => x.Id).ToList();

            Assert.Equal(10, orderedResult.Count);
            Assert.Equal("User11", orderedResult.First().FirstName);
            Assert.Equal("User20", orderedResult.Last().FirstName);
        }

        [Fact]
        public async Task ApplyPagination_Disabled_ReturnsAll()
        {
            using var db = CreateDbContext();
            db.Users.AddRange(
                new User { Id = 1, FirstName = "Alice", LastName = "Wick" },
                new User { Id=  2, FirstName = "Bob", LastName = "John" }
            );
            db.SaveChanges();

            var qo = new GetUsersQueryObject();
            // no pagination enabled

            var executor = new QueryExecutor(db);
            var result = await executor.ExecuteAsync<User, IReadOnlyList<User>>(qo, CancellationToken.None);

            Assert.Equal(2, result.Count);
        }
    }
}
