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

        public async Task UnfollowAsync(string currentUserId, string userToUnfollowId)
        {
            ApplicationUser currentUser = await _userRepo.GetUserByIdAsync(currentUserId);
            ApplicationUser userToUnfollow = await _userRepo.GetUserByIdAsync(userToUnfollowId);

            await _followRepo.RemoveFollowAsync(currentUser, userToUnfollow);
        }

        public Task<bool> IsFollowingAsync(string userId, string userToFollowId)
        {
            return _followRepo.IsFollowingAsync(userId, userToFollowId);
        }

        public Task<int> GetFollowersCountAsync(string userId)
        {
            return _followRepo.GetFollowersCountAsync(userId);
        }

        public Task<int> GetFollowingCountAsync(string userId)
        {
            return _followRepo.GetFollowingCountAsync(userId);
        }

        public Task<List<string>> GetFollowingUserIdsAsync(string userId)
        {
            return _followRepo.GetFollowingUserIdsAsync(userId);
        }
    }
}
