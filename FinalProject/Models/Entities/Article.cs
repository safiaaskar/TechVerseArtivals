using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entities
{
    public class Article
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }
        public string Body { get; set; }

        [DataType(DataType.Date)]
        [CustomValidation(typeof(Article), nameof(ValidatePublishDate))]
        public DateTime PublishDate { get; set; }

        public string? Image { get; set; } // store path (png/jpg)

        // Relations
        public int? AuthorId { get; set; }
        public virtual Author? Author { get; set; }

        public int? TopicId { get; set; }
        public virtual Topic? Topic { get; set; }

        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

        public bool IsArchived { get; set; } = false;

        [NotMapped]
        public string? AuthorName => Author?.Name;

        [NotMapped]
        public string? DepartmentName => Department?.Name;


        // Validation Method
        public static ValidationResult ValidatePublishDate(DateTime publishDate, ValidationContext context)
        {
            if (publishDate.Year < 1800)
            {
                return new ValidationResult("Publish date must be after year 1800.");
            }
            return ValidationResult.Success;
        }
    }
}
