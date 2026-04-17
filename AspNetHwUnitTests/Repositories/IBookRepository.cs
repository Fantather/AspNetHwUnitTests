using AspNetHwUnitTests.Models;

namespace AspNetHwUnitTests.Repositories
{
    public interface IBookRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book book);
        Task<bool> UpdateAsync(Book book);
        Task<bool> DeleteByIdAsync(int id);
    }
}
