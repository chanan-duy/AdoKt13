using AdoKt13.Data;
using AdoKt13.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdoKt13.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
	private readonly AppDbContext _context;

	public BookController(AppDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<BookDto>), 200)]
	public async Task<ActionResult<IEnumerable<BookDto>>> GetBooks()
	{
		var books = await _context.Books
			.AsNoTracking()
			.Include(b => b.Author)
			.Select(b => new BookDto
			{
				Id = b.Id,
				Title = b.Title,
				Isbn = b.Isbn,
				PublicationYear = b.PublicationYear,
				FkAuthorId = b.FkAuthorId,
				AuthorName = b.Author != null ? b.Author.Name : null,
			})
			.ToListAsync();

		return Ok(books);
	}

	[HttpGet("{id:int}")]
	[ProducesResponseType(404)]
	[ProducesResponseType(typeof(BookDto), 200)]
	public async Task<ActionResult<BookDto>> GetBook(int id)
	{
		var book = await _context.Books
			.AsNoTracking()
			.Include(b => b.Author)
			.Where(b => b.Id == id)
			.Select(b => new BookDto
			{
				Id = b.Id,
				Title = b.Title,
				Isbn = b.Isbn,
				PublicationYear = b.PublicationYear,
				FkAuthorId = b.FkAuthorId,
				AuthorName = b.Author != null ? b.Author.Name : null,
			})
			.FirstOrDefaultAsync();

		if (book == null)
		{
			return NotFound("Book not found");
		}

		return Ok(book);
	}

	[HttpPost]
	[ProducesResponseType(typeof(BookDto), 201)]
	[ProducesResponseType(400)]
	public async Task<ActionResult<BookDto>> CreateBook(BookCreateUpdateDto bookDto)
	{
		var authorExists = await _context.Authors.AnyAsync(a => a.Id == bookDto.FkAuthorId);
		if (!authorExists)
		{
			return BadRequest("Author does not exist");
		}

		var book = new BookEntity
		{
			Title = bookDto.Title,
			Isbn = bookDto.Isbn,
			PublicationYear = bookDto.PublicationYear,
			FkAuthorId = bookDto.FkAuthorId,
		};

		_context.Books.Add(book);
		await _context.SaveChangesAsync();

		var createdBook = await _context.Books
			.AsNoTracking()
			.Include(b => b.Author)
			.Where(b => b.Id == book.Id)
			.Select(b => new BookDto
			{
				Id = b.Id,
				Title = b.Title,
				Isbn = b.Isbn,
				PublicationYear = b.PublicationYear,
				FkAuthorId = b.FkAuthorId,
				AuthorName = b.Author != null ? b.Author.Name : null,
			})
			.FirstAsync();

		return CreatedAtAction(nameof(GetBook), new { id = book.Id }, createdBook);
	}

	[HttpPut("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	[ProducesResponseType(400)]
	public async Task<IActionResult> UpdateBook(int id, BookCreateUpdateDto bookDto)
	{
		var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);

		if (book == null)
		{
			return NotFound("Book not found");
		}

		var authorExists = await _context.Authors.AnyAsync(a => a.Id == bookDto.FkAuthorId);
		if (!authorExists)
		{
			return BadRequest("Author does not exist");
		}

		book.Title = bookDto.Title;
		book.Isbn = bookDto.Isbn;
		book.PublicationYear = bookDto.PublicationYear;
		book.FkAuthorId = bookDto.FkAuthorId;

		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpDelete("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> DeleteBook(int id)
	{
		var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
		if (book == null)
		{
			return NotFound("Book not found");
		}

		_context.Books.Remove(book);
		await _context.SaveChangesAsync();

		return NoContent();
	}
}
