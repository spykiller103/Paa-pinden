using PaaPinden.Data;
using PaaPinden.Models;
using Microsoft.EntityFrameworkCore;

namespace PaaPinden.Persistence
{
    public class FollowRepo : IFollowRepo
    {
        private readonly IDbContextFactory<PaaPindenContext> _contextFactory;

        public FollowRepo(IDbContextFactory<PaaPindenContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task AddFollowAsync(ApplicationUser currentUser, ApplicationUser userToFollow)
        {
            bool alreadyFollowing = await IsFollowingAsync(currentUser.Id, userToFollow.Id);
            if (alreadyFollowing)
            {
                return;
            }

            Follow follow = new Follow(currentUser, userToFollow);

            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            context.Follows.Add(follow);

            await context.SaveChangesAsync();

        }
        public async Task RemoveFollowAsync(ApplicationUser user, ApplicationUser userToUnfollow)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            Follow? follow = await context.Follows
                .SingleOrDefaultAsync(f => f.FollowerUserId == user.Id && f.FollowingUserId == userToUnfollow.Id);

            if (follow is not null)
            {
                context.Follows.Remove(follow);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<ApplicationUser>> GetFollowersAsync(ApplicationUser user)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            return await context.Follows
                .Where(f => f.FollowingUserId == user.Id)
                .Select(f => f.Follower)
                .ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetFollowingAsync(ApplicationUser user)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            return await context.Follows
                .Where(f => f.FollowerUserId == user.Id)
                .Select(f => f.Following)
                .ToListAsync();
        }

        public async Task<bool> IsFollowingAsync(string followerUserId, string followingUserId)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            return await context.Follows.AnyAsync(f =>
                f.FollowerUserId == followerUserId && f.FollowingUserId == followingUserId);
        }

        public async Task<int> GetFollowersCountAsync(string userId)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            return await context.Follows.CountAsync(f => f.FollowingUserId == userId);
        }

        public async Task<int> GetFollowingCountAsync(string userId)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            return await context.Follows.CountAsync(f => f.FollowerUserId == userId);
        }

        public async Task<List<string>> GetFollowingUserIdsAsync(string userId)
        {
            await using PaaPindenContext context = await _contextFactory.CreateDbContextAsync();
            return await context.Follows
                .Where(f => f.FollowerUserId == userId)
                .Select(f => f.FollowingUserId)
                .ToListAsync();
        }
    }
}
