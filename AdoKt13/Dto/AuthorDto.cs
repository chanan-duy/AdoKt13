using System.ComponentModel.DataAnnotations;

// ReSharper disable PropertyCanBeMadeInitOnly.Global
// ReSharper disable AutoPropertyCanBeMadeGetOnly.Global

namespace AdoKt13.Dto;

public class AuthorDto
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;
	public string? Bio { get; set; }
	public List<BookShortDto> Books { get; set; } = [];
}

public class AuthorCreateUpdateDto
{
	[Required(ErrorMessage = "Author name is required")]
	[StringLength(100)]
	public string Name { get; set; } = string.Empty;

	[StringLength(1000)]
	public string? Bio { get; set; }
}

public class BookShortDto
{
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
}
