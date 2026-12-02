using PaaPinden.Models;

namespace PaaPinden.DTO
{
    public class PostDTO
    {
        public int Id { get; set; }
        public PostCategory PostCategory { get; set; }
        public string ApplicationUserId { get; set; }
        public DateTime PostDate { get; set; }
        public string? Description { get; set; }
        public string MediaPath { get; set; }
    }
}
