using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entities
{
    public class Topic
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }
        public bool IsArchived { get; set; } = false;

        public int? DepartmentId { get; set; } 
        public virtual Department? Department { get; set; }

        public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

        [NotMapped]
        public int CountOfArticles => Articles?.Count ?? 0;

        [NotMapped]
        public bool HasMoreThanFiveArticles => CountOfArticles > 5;
    }
}
