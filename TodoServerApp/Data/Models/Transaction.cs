using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите сумму")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Сумма должна быть больше 0")]
        public decimal Amount { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Укажите дату")]
        public DateTime Date { get; set; } = DateTime.Today;

        [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}