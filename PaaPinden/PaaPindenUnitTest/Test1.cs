using Microsoft.EntityFrameworkCore;
using PaaPinden.Data;
using PaaPinden.Models;
using PaaPinden.Persistence;

namespace PaaPindenUnitTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public async Task CreateProject_SavesProjectToDatabase()
        {
            // Arrange
            DbContextOptions<PaaPindenContext> options = new DbContextOptionsBuilder<PaaPindenContext>()
                .UseInMemoryDatabase($"ProjectTest-{Guid.NewGuid()}")
                .Options;
            ProjectRepo projectRepo = new(options);
            string[,] cells =
            {
                { "red", "blue" },
                { "green", "yellow" }
            };

            // Act
            await projectRepo.CreateProjectAsync(
                "Test project",
                "Cotton yarn",
                "4 mm",
                "test-user-id",
                cells);

            // Assert
            await using PaaPindenContext context = new(options);
            Project? savedProject = await context.Projects.SingleOrDefaultAsync();

            Assert.IsNotNull(savedProject);
            Assert.AreEqual("Test project", savedProject.Name);
            Assert.AreEqual("Cotton yarn, pinde 4 mm", savedProject.Description);
            Assert.AreEqual("test-user-id", savedProject.ApplicationUserId);
            StringAssert.Contains(savedProject.GridColorsJson, "red");
            StringAssert.Contains(savedProject.GridColorsJson, "yellow");
        }

        [TestMethod]
        public async Task CreatePind_SavesPindToDatabase()
        {
            // Arrange
            DbContextOptions<PaaPindenContext> options = new DbContextOptionsBuilder<PaaPindenContext>()
                .UseInMemoryDatabase($"PindTest-{Guid.NewGuid()}")
                .Options;

            await using PaaPindenContext context = new(options);
            PindRepo pindRepo = new(context);
            Pind pind = new()
            {
                MediaPath = "posts/test-image.jpg",
                Description = "Test pind",
                PostDate = DateTime.UtcNow,
                ApplicationUserId = "test-user-id"
            };

            // Act
            Pind savedPind = await pindRepo.CreatePindAsync(pind);

            // Assert
            Pind? pindFromDatabase = await context.Pinds.SingleOrDefaultAsync();

            Assert.IsNotNull(pindFromDatabase);
            Assert.AreEqual(savedPind.Id, pindFromDatabase.Id);
            Assert.AreEqual("posts/test-image.jpg", pindFromDatabase.MediaPath);
            Assert.AreEqual("Test pind", pindFromDatabase.Description);
            Assert.AreEqual(PostCategory.Pind, pindFromDatabase.PostCategory);
            Assert.AreEqual("test-user-id", pindFromDatabase.ApplicationUserId);
            Assert.AreEqual(pind.PostDate, pindFromDatabase.PostDate);
        }

        [TestMethod]
        public async Task Follow_IsNotDuplicated_AndCanBeRemoved()
        {
            DbContextOptions<PaaPindenContext> options = new DbContextOptionsBuilder<PaaPindenContext>()
                .UseInMemoryDatabase($"FollowTest-{Guid.NewGuid()}")
                .Options;

            await using PaaPindenContext context = new(options);
            ApplicationUser follower = new()
            {
                Id = "follower-id",
                UserName = "follower",
                FirstName = "Test",
                LastName = "Follower"
            };
            ApplicationUser userToFollow = new()
            {
                Id = "following-id",
                UserName = "following",
                FirstName = "Test",
                LastName = "Following"
            };
            context.Users.AddRange(follower, userToFollow);
            await context.SaveChangesAsync();

            FollowRepo followRepo = new(new TestDbContextFactory(options));

            await followRepo.AddFollowAsync(follower, userToFollow);
            await followRepo.AddFollowAsync(follower, userToFollow);

            Assert.AreEqual(1, await context.Follows.CountAsync());
            Assert.IsTrue(await followRepo.IsFollowingAsync(follower.Id, userToFollow.Id));
            Assert.AreEqual(0, await followRepo.GetFollowersCountAsync(follower.Id));
            Assert.AreEqual(1, await followRepo.GetFollowingCountAsync(follower.Id));
            Assert.AreEqual(1, await followRepo.GetFollowersCountAsync(userToFollow.Id));
            Assert.AreEqual(0, await followRepo.GetFollowingCountAsync(userToFollow.Id));

            await followRepo.RemoveFollowAsync(follower, userToFollow);

            Assert.AreEqual(0, await context.Follows.CountAsync());
            Assert.IsFalse(await followRepo.IsFollowingAsync(follower.Id, userToFollow.Id));
        }

        private sealed class TestDbContextFactory : IDbContextFactory<PaaPindenContext>
        {
            private readonly DbContextOptions<PaaPindenContext> options;

            public TestDbContextFactory(DbContextOptions<PaaPindenContext> options)
            {
                this.options = options;
            }

            public PaaPindenContext CreateDbContext()
            {
                return new PaaPindenContext(options);
            }

            public Task<PaaPindenContext> CreateDbContextAsync(CancellationToken cancellationToken = default)
            {
                return Task.FromResult(new PaaPindenContext(options));
            }
        }
    }
}
