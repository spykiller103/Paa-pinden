using PaaPinden.Data;

namespace PaaPinden.Persistence
{
    public interface IFollowRepo
    {
        Task<List<ApplicationUser>> GetFollowersAsync(ApplicationUser user);
        Task<List<ApplicationUser>> GetFollowingAsync(ApplicationUser user);
        Task AddFollowAsync(ApplicationUser user, ApplicationUser userToFollow);
        Task RemoveFollowAsync(ApplicationUser user, ApplicationUser userToUnfollow);
        Task<bool> IsFollowingAsync(string followerUserId, string followingUserId);
        Task<int> GetFollowersCountAsync(string userId);
        Task<int> GetFollowingCountAsync(string userId);
        Task<List<string>> GetFollowingUserIdsAsync(string userId);
    }
}
