using AdoKt13.Data;
using AdoKt13.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdoKt13.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
	private readonly AppDbContext _context;

	public AuthorController(AppDbContext context)
	{
		_context = context;
	}

	[HttpGet]
	[ProducesResponseType(typeof(IEnumerable<AuthorDto>), 200)]
	public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAuthors()
	{
		var authors = await _context.Authors
			.AsNoTracking()
			.Include(a => a.Books)
			.Select(a => new AuthorDto
			{
				Id = a.Id,
				Name = a.Name,
				Bio = a.Bio,
				Books = a.Books.Select(b => new BookShortDto
				{
					Id = b.Id,
					Title = b.Title,
				}).ToList(),
			})
			.ToListAsync();

		return Ok(authors);
	}

	[HttpGet("{id:int}")]
	[ProducesResponseType(404)]
	[ProducesResponseType(typeof(AuthorDto), 200)]
	public async Task<ActionResult<AuthorDto>> GetAuthor(int id)
	{
		var author = await _context.Authors
			.AsNoTracking()
			.Include(a => a.Books)
			.Where(a => a.Id == id)
			.Select(a => new AuthorDto
			{
				Id = a.Id,
				Name = a.Name,
				Bio = a.Bio,
				Books = a.Books.Select(b => new BookShortDto
				{
					Id = b.Id,
					Title = b.Title,
				}).ToList(),
			})
			.FirstOrDefaultAsync();

		if (author == null)
		{
			return NotFound("Author not found");
		}

		return Ok(author);
	}

	[HttpPost]
	[ProducesResponseType(typeof(AuthorDto), 201)]
	public async Task<ActionResult<AuthorDto>> CreateAuthor(AuthorCreateUpdateDto authorDto)
	{
		var author = new AuthorEntity
		{
			Name = authorDto.Name,
			Bio = authorDto.Bio,
		};

		_context.Authors.Add(author);
		await _context.SaveChangesAsync();

		var createdAuthor = new AuthorDto
		{
			Id = author.Id,
			Name = author.Name,
			Bio = author.Bio,
			Books = [],
		};

		return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, createdAuthor);
	}

	[HttpPut("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> UpdateAuthor(int id, AuthorCreateUpdateDto authorDto)
	{
		var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);

		if (author == null)
		{
			return NotFound("Author not found");
		}

		author.Name = authorDto.Name;
		author.Bio = authorDto.Bio;

		await _context.SaveChangesAsync();

		return NoContent();
	}

	[HttpDelete("{id:int}")]
	[ProducesResponseType(204)]
	[ProducesResponseType(404)]
	public async Task<IActionResult> DeleteAuthor(int id)
	{
		var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);
		if (author == null)
		{
			return NotFound("Author not found");
		}

		_context.Authors.Remove(author);
		await _context.SaveChangesAsync();

		return NoContent();
	}
}
