using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data.Models
{
    public enum CategoryType
    {
        Income,
        Expense
    }

    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название категории")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Выберите тип категории")]
        public CategoryType Type { get; set; }
    }
}