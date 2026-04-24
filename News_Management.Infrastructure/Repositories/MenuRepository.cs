using News_Management.Application.Interfaces;
using News_Management.Domain.Entities;
using News_Management.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace News_Management.Infrastructure.Repositories
{
    public class MenuRepository : IMenuRepository
    {
        //**********
        private readonly NewsManagementDbContext _context;
        public MenuRepository(NewsManagementDbContext context)
        {
            _context = context;
        }
        //**********


        public async Task<IEnumerable<Menu>> GetAllAsync()
        {
            return await _context.Menus.ToListAsync();
        }

        public async Task<Menu?> GetByIdAsync(int id)
        {
            return await _context.Menus.FindAsync(id);
        }

        public async Task CreateAsync(Menu menu)
        {
            await _context.Menus.AddAsync(menu);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Menu menu)
        {
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Menu menu)
        {
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync();
        }
    }
}
