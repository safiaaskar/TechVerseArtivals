using FinalProject.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models.DBContext
{
    public class ArticleContext : DbContext
    {
        public ArticleContext(DbContextOptions<ArticleContext> options) : base(options)
        {
        }
        public ArticleContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseLazyLoadingProxies().UseSqlServer("Data Source =Safia-Askar\\SQLEXPRESS;" +
                " Initial Catalog = ArticleDB;" +
                " Integrated Security = True;" +
                " Trust Server Certificate = True");

        // DbSets (Tables)
        public DbSet<Author> Authors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Topic> Topics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Department - Manager
            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany(a => a.ManagedDepartments)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Author - Department
            modelBuilder.Entity<Author>()
                .HasOne(a => a.Department)
                .WithMany(d => d.Authors)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // Article - Author
            modelBuilder.Entity<Article>()
                .HasOne(ar => ar.Author)
                .WithMany(a => a.Articles)
                .HasForeignKey(ar => ar.AuthorId)
                .OnDelete(DeleteBehavior.SetNull);

            // Article - Topic
            modelBuilder.Entity<Article>()
                .HasOne(ar => ar.Topic)
                .WithMany(t => t.Articles)
                .HasForeignKey(ar => ar.TopicId)
                .OnDelete(DeleteBehavior.SetNull);

            // Topic - Department
            modelBuilder.Entity<Topic>()
                .HasOne(t => t.Department)
                .WithMany(d => d.Topics)
                .HasForeignKey(t => t.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // Article - Department
            modelBuilder.Entity<Department>()
               .HasMany(d => d.Articles)
               .WithOne(a => a.Department)
               .HasForeignKey(a => a.DepartmentId)
               .OnDelete(DeleteBehavior.SetNull);


            // Unique constraint for Topic.Name
            modelBuilder.Entity<Topic>()
                .HasIndex(t => t.Name)
                .IsUnique();
            // Unique constraint for Department.Name
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Name)
                .IsUnique();

            modelBuilder.Entity<Author>().HasQueryFilter(a => !a.IsArchived);
            modelBuilder.Entity<Article>().HasQueryFilter(a => !a.IsArchived);
            modelBuilder.Entity<Department>().HasQueryFilter(d => !d.IsArchived);
            modelBuilder.Entity<Topic>().HasQueryFilter(t => !t.IsArchived);


        }

    }
}
