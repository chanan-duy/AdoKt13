using Microsoft.EntityFrameworkCore;

namespace AdoKt13.Data;

public static class AppDbSeeder
{
	public static async Task SeedAsync(AppDbContext dbContext)
	{
		if (await dbContext.Authors.AnyAsync() || await dbContext.Books.AnyAsync())
		{
			return;
		}

		var authors = new[]
		{
			new AuthorEntity
			{
				Name = "George",
				Bio = "bio1",
			},
			new AuthorEntity
			{
				Name = "Jane",
				Bio = "bio2",
			},
		};

		await dbContext.Authors.AddRangeAsync(authors);
		await dbContext.SaveChangesAsync();

		var books = new[]
		{
			new BookEntity
			{
				Title = "1984",
				PublicationYear = 1949,
				FkAuthorId = authors[0].Id,
			},
			new BookEntity
			{
				Title = "Animal",
				PublicationYear = 1945,
				FkAuthorId = authors[0].Id,
			},
			new BookEntity
			{
				Title = "Pride",
				PublicationYear = 1813,
				FkAuthorId = authors[1].Id,
			},
		};

		await dbContext.Books.AddRangeAsync(books);
		await dbContext.SaveChangesAsync();
	}
}
