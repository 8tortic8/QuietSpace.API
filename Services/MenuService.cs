using CyberCafe.API.Data;
using CyberCafe.API.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CyberCafe.API.Services
{
    public class MenuService
    {
        private readonly AppDbContext _context;

        public MenuService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<MenuItemDto>> GetAllMenuItemsAsync(string? category = null)
        {
            var query = _context.MenuItems.Where(m => m.IsAvailable);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(m => m.Category == category);

            var items = await query.OrderBy(m => m.Category).ThenBy(m => m.Name).ToListAsync();

            return items.Select(m => new MenuItemDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                Category = m.Category,
                ImageUrl = m.ImageUrl,
                IsAvailable = m.IsAvailable
            }).ToList();
        }

        public async Task<MenuItemDto?> GetMenuItemByIdAsync(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return null;

            return new MenuItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Price = item.Price,
                Category = item.Category,
                ImageUrl = item.ImageUrl,
                IsAvailable = item.IsAvailable
            };
        }
    }
}
