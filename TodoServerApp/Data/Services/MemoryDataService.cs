using TodoServerApp.Data.Interfaces;
using TodoServerApp.Data.Models;

namespace TodoServerApp.Data.Services
{
    public class MemoryDataService : IDataService
    {
        private static readonly List<Category> Categories = new()
        {
            new() { Id = 1, Name = "Зарплата", Type = CategoryType.Income },
            new() { Id = 2, Name = "Продукты", Type = CategoryType.Expense }
        };

        private static readonly List<Transaction> Transactions = new()
        {
            new() { Id = 1, Amount = 50000, Description = "Зарплата", Date = DateTime.Today, CategoryId = 1 },
            new() { Id = 2, Amount = 1500, Description = "Продукты", Date = DateTime.Today, CategoryId = 2 }
        };

        public Task<IEnumerable<Transaction>> GetTransactionsAsync()
            => Task.FromResult<IEnumerable<Transaction>>(Transactions);

        public Task<Transaction> GetTransactionAsync(int id)
            => Task.FromResult(Transactions.First(t => t.Id == id));

        public Task SaveTransactionAsync(Transaction transaction) => Task.CompletedTask;

        public Task DeleteTransactionAsync(int id) => Task.CompletedTask;

        public Task<IEnumerable<Category>> GetCategoriesAsync()
            => Task.FromResult<IEnumerable<Category>>(Categories);

        public Task<Category> GetCategoryAsync(int id)
            => Task.FromResult(Categories.First(c => c.Id == id));

        public Task SaveCategoryAsync(Category category) => Task.CompletedTask;

        public Task DeleteCategoryAsync(int id) => Task.CompletedTask;
    }
}