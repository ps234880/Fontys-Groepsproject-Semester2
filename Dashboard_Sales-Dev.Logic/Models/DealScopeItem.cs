namespace Dashboard_Sales_Dev.Logic.Models;

public class DealScopeItem
{
    public int Id { get; set; }
    public int DealId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ClientWords { get; set; }
    public string Priority { get; set; } = "Medium";
    public bool InScope { get; set; }
    public string? EffortLevel { get; set; }
    public List<Module> Modules { get; set; } = new();
}
