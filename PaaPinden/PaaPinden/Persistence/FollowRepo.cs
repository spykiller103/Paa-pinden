using PaaPinden.Data;
using PaaPinden.Models;
using Microsoft.EntityFrameworkCore;

namespace PaaPinden.Persistence
{
    public class FollowRepo : IFollowRepo
    {
        private readonly PaaPindenContext _context;

        public FollowRepo(PaaPindenContext context)
        {
            _context = context;
        }
        public async Task AddFollowAsync(ApplicationUser currentUser, ApplicationUser userToFollow)
        {
            bool alreadyFollowing = await IsFollowingAsync(currentUser.Id, userToFollow.Id);
            if (alreadyFollowing)
            {
                return;
            }

            Follow follow = new Follow(currentUser, userToFollow);

            _context.Follows.Add(follow);

            await _context.SaveChangesAsync();

        }
        public async Task RemoveFollowAsync(ApplicationUser user, ApplicationUser userToUnfollow)
        {
            Follow? follow = await _context.Follows
                .SingleOrDefaultAsync(f => f.FollowerUserId == user.Id && f.FollowingUserId == userToUnfollow.Id);

            if (follow is not null)
            {
                _context.Follows.Remove(follow);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ApplicationUser>> GetFollowersAsync(ApplicationUser user)
        {
            return await _context.Follows
                .Where(f => f.FollowingUserId == user.Id)
                .Select(f => f.Follower)
                .ToListAsync();
        }

        public async Task<List<ApplicationUser>> GetFollowingAsync(ApplicationUser user)
        {
            return await _context.Follows
                .Where(f => f.FollowerUserId == user.Id)
                .Select(f => f.Following)
                .ToListAsync();
        }

        public Task<bool> IsFollowingAsync(string followerUserId, string followingUserId)
        {
            return _context.Follows.AnyAsync(f =>
                f.FollowerUserId == followerUserId && f.FollowingUserId == followingUserId);
        }

        public Task<int> GetFollowersCountAsync(string userId)
        {
            return _context.Follows.CountAsync(f => f.FollowingUserId == userId);
        }

        public Task<int> GetFollowingCountAsync(string userId)
        {
            return _context.Follows.CountAsync(f => f.FollowerUserId == userId);
        }
    }
}
