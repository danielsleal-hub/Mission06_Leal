using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Leal.Models.Scaffolded
{
    public partial class Movie
    {
        [Key]
        public int MovieId { get; set; }

        // Foreign key to Categories table
        public int? CategoryId { get; set; }

        // Required fields for Mission 7
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Year is required.")]
        [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }

        // Stored as 0 (No) or 1 (Yes) in database
        [Required(ErrorMessage = "Edited field is required.")]
        [Range(0, 1)]
        public int Edited { get; set; }

        public string? LentTo { get; set; }

        // Required for Mission 7
        [Required(ErrorMessage = "CopiedToPlex field is required.")]
        [Range(0, 1)]
        public int CopiedToPlex { get; set; }

        // Optional notes
        [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
        public string? Notes { get; set; }

        // Navigation property
        [ForeignKey("CategoryId")]
        [InverseProperty("Movies")]
        public virtual Category? Category { get; set; }
    }
}