using System.Diagnostics.Eventing.Reader;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;
using ProductAPI.Models;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
	private readonly ApplicationDbContext _context;

	public CategoryController(ApplicationDbContext context)
	{
		_context = context;
	}

	// GET: api/category
	[HttpGet]
	public async Task<IActionResult> GetAll()
	{
		var categories = await _context.Categories.ToListAsync();
		return Ok(categories);
	}

	// GET: api/category/{id}
	[HttpGet("{id}")]
	public async Task<IActionResult> GetById(int id)
	{
		var category = await _context.Categories.FindAsync(id);
		if (category == null) return NotFound();
		return Ok(category);
	}

	// POST: api/category
	[HttpPost]
	public async Task<IActionResult> Create([FromBody] CategoryCreateRequest request)
	{
		var category = new Category { Name = request.Name };
		_context.Categories.Add(category);
		await _context.SaveChangesAsync();
		return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
	}

	// PUT: api/category/{id}
	[HttpPut("{id}")]
	public async Task<IActionResult> Update(int id, [FromBody] CategoryCreateRequest request)
	{
		var category = await _context.Categories.FindAsync(id);
		if (category == null) return NotFound();

		category.Name = request.Name;
		await _context.SaveChangesAsync();
		return NoContent();
	}

	// DELETE: api/category/{id}
	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete(int id)
	{
		var category = await _context.Categories.FindAsync(id);
		if (category == null) return NotFound();

		_context.Categories.Remove(category);
		await _context.SaveChangesAsync();
		return NoContent();
	}
}