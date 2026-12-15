using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ChristmasTreeLotAPI.Models;
using ChristmasTreeLotAPI.Data;

namespace ChristmasTreeLotAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TreesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public TreesController(ApplicationDbContext context)
    {
        _context = context;
    }
    // GET: api/Trees
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tree>>> GetTrees()
    {
        return await _context.Trees.OrderBy(x => x.Price).ToListAsync();
    }
    // GET: api/Trees/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Tree>> GetTree(int id)
    {
        var tree = await _context.Trees.FindAsync(id);
        if (tree == null)
        {
            return NotFound();
        }
        return tree;
    }
    // GET /api/trees/budget/{maxPrice}
    [HttpGet("budget/{price:int}")]
    public async Task<ActionResult<IEnumerable<Tree>>> GetTreesWithBudget(int price)
    {
        return await _context.Trees.Where(x => x.Price <= price && x.IsSold == false).OrderBy(x => x.Price).ToListAsync();
    }
    // POST: api/Trees
    [HttpPost]
    public async Task<ActionResult<Tree>> PostTree(CreateTreeDTO dto)
    {
        var tree = new Tree
        {
            Species = dto.Species,
            Grower = dto.Grower,
            HeightCm = dto.HeightCm,
            Price = dto.Price,
            IsPotted = dto.IsPotted,
            IsSold = false
        };
        _context.Trees.Add(tree);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTree), new { id = tree.Id }, tree);
    }
    // PUT: api/Trees/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutTree(int id, UpdateTreeDTO dto)
    {
        Tree? tobeUpdatedTree = await _context.Trees.FindAsync(id);
        if (tobeUpdatedTree is null)
        {
            return NotFound();
        }
        tobeUpdatedTree.Species = dto.Species;
        tobeUpdatedTree.Grower = dto.Grower;
        tobeUpdatedTree.HeightCm = dto.HeightCm;
        tobeUpdatedTree.Price = dto.Price;
        tobeUpdatedTree.IsPotted = dto.IsPotted;
        tobeUpdatedTree.IsSold = dto.IsSold;
        return NoContent();

    }
    // DELETE: api/Trees/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTree(int id)
    {
        var tree = await _context.Trees.FindAsync(id);
        if (tree == null)
        {
            return NotFound();
        }
        _context.Trees.Remove(tree);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private bool TreeExists(int? id)
    {
        return _context.Trees.Any(e => e.Id == id);
    }
}