namespace HerryWijayaPortfolio2026API.Models.ToDoList
{
    public class UpdateTodoDto
    {
        public string Name { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }
}
