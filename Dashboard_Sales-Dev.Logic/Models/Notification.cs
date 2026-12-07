namespace Dashboard_Sales_Dev.Logic.Models;

public class Notification
{
    public int Id { get; set; }
    public int DealId { get; set; }
    public string DealTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }
}
