using PaaPinden.Data;

namespace PaaPinden.Persistence
{
    public interface IFollowRepo
    {
        Task<List<ApplicationUser>> GetFollowersAsync(ApplicationUser user);
        Task<List<ApplicationUser>> GetFollowingAsync(ApplicationUser user);
        Task FollowAsync(ApplicationUser user, ApplicationUser userToFollow);
        Task UnfollowAsync(ApplicationUser user, ApplicationUser userToUnfollow);

    }
}
