using Apex.Catering.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodItemsController : ControllerBase
{
    private readonly CateringDbContext _context;

    public FoodItemsController(CateringDbContext context)
    {
        _context = context;
    }

    //GET: FoodItems
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FoodItem>>> GetFoodItems()
    {
        return await _context.FoodItems.ToListAsync();
    }


    ///GET: FoodItem IDs
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FoodItem>> GetFoodItem(int id)
    {
        var foodItem = await _context.FoodItems.FindAsync(id);
        if (foodItem == null)
        {
            return NotFound();
        }

        return foodItem;
    }

    ///POST: FoodItems
    [HttpPost]
    public async Task<ActionResult<FoodItem>> CreateFoodItem(FoodItem foodItem)
    {
        _context.FoodItems.Add(foodItem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetFoodItem), new { id = foodItem.FoodItemId }, foodItem);
    }

    ///PUT: FoodItem IDs
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateFoodItem(int id, FoodItem foodItem)
    {
        if (id != foodItem.FoodItemId)
        {
            return BadRequest();
        }

        var existingFoodItem = await _context.FoodItems.FindAsync(id);
        if (existingFoodItem == null)
        {
            return NotFound();
        }

        existingFoodItem.Description = foodItem.Description;
        existingFoodItem.UnitPrice = foodItem.UnitPrice;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    //DELETE: FoodItem IDs
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteFoodItem(int id)
    {
        var foodItem = await _context.FoodItems.FindAsync(id);
        if (foodItem == null)
        {
            return NotFound();
        }

        _context.FoodItems.Remove(foodItem);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
