using Microsoft.EntityFrameworkCore;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; } = null!;

        public DbSet<Book> Books { get; set; } = null!;

        public DbSet<BookType> BookTypes { get; set; } = null!;

        public DbSet<Member> Members { get; set; } = null!;

        public DbSet<Borrowing> Borrowings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Borrowing>()
                .Property(b => b.Id)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}