using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt13.Data;

[Table("books")]
[PrimaryKey(nameof(Id))]
public class BookEntity
{
	[Column("id")]
	public int Id { get; set; }

	[Required(ErrorMessage = "Book title is required")]
	[StringLength(200)]
	[Column("title")]
	public string Title { get; set; } = string.Empty;

	[StringLength(20)]
	[Column("isbn")]
	public string? Isbn { get; set; }

	[Column("publication_year")]
	public int? PublicationYear { get; set; }

	[Required]
	[Column("fk_author_id")]
	public int FkAuthorId { get; set; }

	public AuthorEntity? Author { get; set; }
}
