using PaaPinden.Data;

namespace PaaPinden.Models
{
    public class Follow
    {
        public Follow()
        {
        }
        public Follow(ApplicationUser user, ApplicationUser userToFollow)
        {
            FollowerUserId = user.Id;
            FollowingUserId = userToFollow.Id;
        }
        public int Id { get; set; }

        public string FollowerUserId { get; set; }
        public string FollowingUserId { get; set; }


        public ApplicationUser Follower { get; set; }
        public ApplicationUser Following { get; set; }
    }
}
