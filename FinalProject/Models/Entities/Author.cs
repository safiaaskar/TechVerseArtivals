using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entities
{
    public enum Gender
    {
        Male,
        Female
    }
    public class Author
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; }

        [DataType(DataType.Date)]
        [CustomValidation(typeof(Author), nameof(ValidateBD))]
        public DateTime BD { get; set; }

        [NotMapped]
        public int Age => DateTime.Now.Year - BD.Year;

        [Required]
        [RegularExpression("Cairo|Giza", ErrorMessage = "Address must be Cairo or Giza")]
        public string Address { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Salary { get; set; }

        // Relations
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

        public bool IsArchived { get; set; } = false;

        public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
        public virtual ICollection<Department> ManagedDepartments { get; set; } = new List<Department>();

        [NotMapped]
        public int CountOfArticles => Articles?.Count ?? 0;

        // Validation Method
        public static ValidationResult ValidateBD(DateTime bd, ValidationContext context)
        {
            var age = DateTime.Now.Year - bd.Year;
            if (age < 20 || age > 50)
            {
                return new ValidationResult("Age must be between 20 and 50 years.");
            }
            return ValidationResult.Success;
        }

    }
}
