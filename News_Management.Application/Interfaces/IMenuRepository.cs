using News_Management.Domain.Entities;

namespace News_Management.Application.Interfaces
{
    public interface IMenuRepository
    {
        Task<IEnumerable<Menu>> GetAllAsync(); //lấy tất cả menu
        Task<Menu> GetByIdAsync(int id);
        Task CreateAsync (Menu menu);// bất đồng bộ
        Task UpdateAsync(Menu menu); //đồng bộ
        Task DeleteAsync(Menu menu);

    }
}