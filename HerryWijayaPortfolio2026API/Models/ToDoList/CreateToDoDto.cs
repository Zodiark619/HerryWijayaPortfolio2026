namespace HerryWijayaPortfolio2026API.Models.ToDoList
{
    public class CreateToDoDto
    {
        public string Name { get; set; }= string.Empty;
        public DateTime? ExpirationDate { get; set; }
    }
}
