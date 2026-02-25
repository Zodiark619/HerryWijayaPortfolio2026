using System.ComponentModel.DataAnnotations;

namespace HerryWijayaPortfolio2026API.Models.ToDoList
{
    public class ToDo
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }=string.Empty;
        public bool IsCompleted { get; set; } = false;
        public DateTime? ExpirationDate { get; set; } 
    }
}
