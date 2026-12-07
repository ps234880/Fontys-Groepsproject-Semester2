namespace Dashboard_Sales_Dev.Logic.Models;

public class DealHistoryEntry
{
    public int Id { get; set; }
    public int DealId { get; set; }
    public string EmployeeName { get; set; } = "Someone";
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
