using CyberCafe.API.DTOs;
using CyberCafe.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CyberCafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly MenuService _menuService;

        public MenuController(MenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MenuItemDto>>> GetMenu([FromQuery] string? category = null)
        {
            var items = await _menuService.GetAllMenuItemsAsync(category);
            return Ok(items);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MenuItemDto>> GetMenuItem(int id)
        {
            var item = await _menuService.GetMenuItemByIdAsync(id);

            if (item == null)
                return NotFound(new { message = "Menu item not found" });

            return Ok(item);
        }
    }
}