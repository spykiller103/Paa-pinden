using Microsoft.AspNetCore.Identity;
using PaaPinden.Models;
namespace PaaPinden.Data;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;

    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string FullName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }
    public string ProfilePicture { get; set; } = "/Content/Images/default-profile-picture.png";
    public string? Biography { get; set; }

    public List<Project> Projects { get; set; } = new();
    public List<Pind> Pinds { get; set; } = new();
    public List<Recipe> Recipes { get; set; } = new();
    public List<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Pind> LikedPinds { get; set; } = new List<Pind>();
    public List<Follow> Followers { get; set; } = new();
    public List<Follow> Following { get; set; } = new();
    public List<Message> ReceivedMessages { get; set; } = new();
    public List<Message> SentMessages { get; set; } = new();
}
