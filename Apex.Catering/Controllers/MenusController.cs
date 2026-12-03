using System.Text.Json.Serialization;
using Apex.Catering.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Apex.Catering.Controllers;



[ApiController]
[Route("api/[controller]")]
public class MenusController : ControllerBase
{

    
    private readonly CateringDbContext _context;

    public MenusController(CateringDbContext context)
    {
        _context = context;
    }

    //GET: Menus
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Menu>>> GetMenus()
    {
        return await _context.Menus
            .Include(m => m.FoodBookings)
            .Include(m => m.MenuFoodItems)
            .ToListAsync();
    }

    //GET: Menu IDs
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Menu>> GetMenu(int id)
    {
        var menu = await _context.Menus
            .Include(m => m.FoodBookings)
            .Include(m => m.MenuFoodItems)
            .FirstOrDefaultAsync(m => m.MenuId == id);
        if (menu == null)
        {
            return NotFound();
        }

        return menu;
    }

    //POST: Menus
    [HttpPost]
    public async Task<ActionResult<Menu>> CreateMenu(Menu menu)
    {
        _context.Menus.Add(menu);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMenu), new { id = menu.MenuId }, menu);
    }

    //PUT: Menu IDs
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMenu(int id, Menu menu)
    {
        if (id != menu.MenuId)
        {
            return BadRequest();
        }

        var existingMenu = await _context.Menus.FindAsync(id);
        if (existingMenu == null)
        {
            return NotFound();
        }

        existingMenu.MenuName = menu.MenuName;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    //DELETE: Menu IDs
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMenu(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null)
        {
            return NotFound();
        }

        _context.Menus.Remove(menu);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
