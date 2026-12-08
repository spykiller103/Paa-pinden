using PaaPinden.Data;
using System.Text.Json.Serialization;

namespace PaaPinden.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime Date { get; set; }

        public int? PindId { get; set; }
        [JsonIgnore]
        public Pind? Pind { get; set; }

        public int? RecipeId { get; set; }
        [JsonIgnore]
        public Recipe? Recipe { get; set; }

        public string? ApplicationUserId { get; set; }
        [JsonIgnore]
        public ApplicationUser ApplicationUser { get; set; }
    }
}
