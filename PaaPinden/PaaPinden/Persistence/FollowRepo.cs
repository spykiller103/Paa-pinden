using PaaPinden.Data;

namespace PaaPinden.Persistence
{
    public class FollowRepo : IFollowRepo
    {
        public Task FollowAsync(ApplicationUser user, ApplicationUser userToFollow)
        {
            throw new NotImplementedException();
        }

        public Task<List<ApplicationUser>> GetFollowersAsync(ApplicationUser user)
        {
            throw new NotImplementedException();
        }

        public Task<List<ApplicationUser>> GetFollowingAsync(ApplicationUser user)
        {
            throw new NotImplementedException();
        }

        public Task UnfollowAsync(ApplicationUser user, ApplicationUser userToUnfollow)
        {
            throw new NotImplementedException();
        }
    }
}
