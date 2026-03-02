using System.ComponentModel.DataAnnotations;

// ReSharper disable PropertyCanBeMadeInitOnly.Global
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global

namespace AdoKt13.Dto;

public class BookDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string? Isbn { get; set; }
	public int? PublicationYear { get; set; }
	public int FkAuthorId { get; set; }
	public string? AuthorName { get; set; }
}

public class BookCreateUpdateDto
{
	[Required(ErrorMessage = "Book title is required")]
	[StringLength(200)]
	public string Title { get; set; } = string.Empty;

	[StringLength(20)]
	public string? Isbn { get; set; }

	public int? PublicationYear { get; set; }

	[Required] public int FkAuthorId { get; set; }
}
