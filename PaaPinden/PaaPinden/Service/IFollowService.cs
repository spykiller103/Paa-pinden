using PaaPinden.Data;

namespace PaaPinden.Service
{
    public interface IFollowService
    {
        Task FollowAsync(string user, string userToFollow);
        Task UnfollowAsync(ApplicationUser user, ApplicationUser userToUnfollow);

    }
}
