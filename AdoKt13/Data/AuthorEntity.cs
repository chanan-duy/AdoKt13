using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// ReSharper disable PropertyCanBeMadeInitOnly.Global

namespace AdoKt13.Data;

[Table("authors")]
[PrimaryKey(nameof(Id))]
public class AuthorEntity
{
	[Column("id")]
	public int Id { get; set; }

	[Required(ErrorMessage = "Author name is required")]
	[StringLength(100)]
	[Column("name")]
	public string Name { get; set; } = string.Empty;

	[StringLength(1000)]
	[Column("bio")]
	public string? Bio { get; set; }

	public ICollection<BookEntity> Books { get; set; } = new List<BookEntity>();
}
