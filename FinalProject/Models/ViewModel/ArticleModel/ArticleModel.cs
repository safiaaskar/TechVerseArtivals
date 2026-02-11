using FinalProject.Models.Entities;

namespace FinalProject.Models.ViewModel.ArticleModel
{
    public class ArticleModel
    {
        public IFormFile? ImageFile { get; set; }

        public Article Article { get; set; } = new Article();

        public List<Author> Authors { get; set; } = new List<Author>();

        public List<Topic> Topics { get; set; } = new List<Topic>();
        public List<Department> Departments { get; set; } = new List<Department>();

    }
}
