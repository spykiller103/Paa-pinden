using PaaPinden.Data;
using PaaPinden.Persistence;

namespace PaaPinden.Service
{
    public class FollowService : IFollowService
    {
        private IUserRepo _userRepo;
        private IFollowRepo _followRepo;

        public FollowService(IUserRepo userRepo, IFollowRepo followRepo)
        {
            _userRepo = userRepo;
            _followRepo = followRepo;
        }

        public async Task FollowAsync(string currentUserId, string userToFollowId)
        {
            ApplicationUser currentUser;
            ApplicationUser userToFollow;

            currentUser = await _userRepo.GetUserByIdAsync(currentUserId);
            userToFollow = await _userRepo.GetUserByIdAsync(userToFollowId);

            await _followRepo.AddFollowAsync(currentUser, userToFollow);
        }
        public Task UnfollowAsync(ApplicationUser user, ApplicationUser userToUnfollow)
        {
            throw new NotImplementedException();
        }
    }
}
