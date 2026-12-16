using Microsoft.EntityFrameworkCore;
using TodoServerApp.Data.Interfaces;
using TodoServerApp.Data.Models;

namespace TodoServerApp.Data.Services
{
    public class MSSQLDataService(ApplicationDbContext context) : IDataService
    {
        public async Task<IEnumerable<Transaction>> GetTransactionsAsync()
        {
            return await context.Transactions
                .Include(t => t.Category)
                .OrderByDescending(t => t.Date)
                .ToArrayAsync();
        }

        public async Task<Transaction> GetTransactionAsync(int id)
        {
            return await context.Transactions
                .Include(t => t.Category)
                .FirstAsync(t => t.Id == id);
        }

        public async Task SaveTransactionAsync(Transaction transaction)
        {
            if (transaction.Id == 0)
            {
                await context.Transactions.AddAsync(transaction);
            }
            else
            {
                context.Transactions.Update(transaction);
            }
            await context.SaveChangesAsync();
        }

        public async Task DeleteTransactionAsync(int id)
        {
            var transaction = await context.Transactions.FirstAsync(t => t.Id == id);
            context.Transactions.Remove(transaction);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await context.Categories.ToArrayAsync();
        }

        public async Task<Category> GetCategoryAsync(int id)
        {
            return await context.Categories.FirstAsync(c => c.Id == id);
        }

        public async Task SaveCategoryAsync(Category category)
        {
            if (category.Id == 0)
            {
                await context.Categories.AddAsync(category);
            }
            else
            {
                context.Categories.Update(category);
            }
            await context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await context.Categories.FirstAsync(c => c.Id == id);
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
        }
    }
}