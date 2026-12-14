using PaaPinden.Data;

namespace PaaPinden.Service
{
    public interface IFollowService
    {
        Task FollowAsync(string userId, string userToFollowId);
        Task UnfollowAsync(string userId, string userToUnfollowId);
        Task<bool> IsFollowingAsync(string userId, string userToFollowId);
        Task<int> GetFollowersCountAsync(string userId);
        Task<int> GetFollowingCountAsync(string userId);
        Task<List<string>> GetFollowingUserIdsAsync(string userId);

    }
}
