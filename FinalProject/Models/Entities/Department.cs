using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entities
{
    public class Department
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreationDate { get; set; } = DateTime.Now;

        public int? ManagerId { get; set; }
        public virtual Author? Manager { get; set; }

        public bool IsArchived { get; set; } = false;

        public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
        public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
        public virtual ICollection<Topic> Topics { get; set; } = new List<Topic>();

        [NotMapped]
        public int CountOfAuthors => Authors?.Count ?? 0;

        [NotMapped]
        public int CountOfArticles => Articles?.Count ?? 0;
        [NotMapped]
        public int CountOfTopics => Topics?.Count ?? 0;
    }
}
