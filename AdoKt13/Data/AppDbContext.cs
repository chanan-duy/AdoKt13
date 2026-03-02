using Microsoft.EntityFrameworkCore;

namespace AdoKt13.Data;

public class AppDbContext : DbContext
{
	public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
	{
	}

	public DbSet<AuthorEntity> Authors { get; set; }
	public DbSet<BookEntity> Books { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<AuthorEntity>()
			.HasMany(a => a.Books)
			.WithOne(b => b.Author)
			.HasForeignKey(b => b.FkAuthorId)
			.OnDelete(DeleteBehavior.Cascade);

		modelBuilder.Entity<BookEntity>()
			.HasIndex(b => b.Isbn)
			.IsUnique();
	}
}
