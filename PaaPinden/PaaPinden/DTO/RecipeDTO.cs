using PaaPinden.Models;
using System.ComponentModel.DataAnnotations;

namespace PaaPinden.DTO
{
    public class RecipeDTO
    {
        [Required(ErrorMessage = "Du skal vælge projektet, som denne opskrift tilhører")]
        public int? ProjectId { get; set; }

        [Required(ErrorMessage = "Du skal vælge en video eller et billede at slå op")]
        public IFormFile? MediaType { get; set; }
        public string? Description { get; set; }
        public TimeOnly TimeUsage { get; set; }
        public double KnittingNeedleSize { get; set; }
    }
}
