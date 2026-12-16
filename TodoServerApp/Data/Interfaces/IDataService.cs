using TodoServerApp.Data.Models;

namespace TodoServerApp.Data.Interfaces
{
    public interface IDataService
    {
        // Транзакции
        Task<IEnumerable<Transaction>> GetTransactionsAsync();
        Task<Transaction> GetTransactionAsync(int id);
        Task SaveTransactionAsync(Transaction transaction);
        Task DeleteTransactionAsync(int id);

        // Категории
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<Category> GetCategoryAsync(int id);
        Task SaveCategoryAsync(Category category);
        Task DeleteCategoryAsync(int id);
    }
}