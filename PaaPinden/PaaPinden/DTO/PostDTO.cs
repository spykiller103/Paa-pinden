using PaaPinden.Data;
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

        public List<string> LikedBy { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();

        public TimeOnly? TimeUsage { get; set; }
        public double? KnittingNeedleSize { get; set; }
        public string? Material { get; set; }
    }
}