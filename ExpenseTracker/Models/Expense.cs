using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class Expense
    {
        [Required]
        public int id { get; set; }
        [Required]

        public string name { get; set; }

        public int amount {  get; set; }

        public DateTime Date { get; set; }
        public string category { get; set; }

    }
}
