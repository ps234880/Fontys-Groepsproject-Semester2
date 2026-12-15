namespace Dashboard_Sales_Dev.Logic.Models;

public record DealFilter(string? Owner, string? Stage, int? MinProbability = null, DateTime? DeadlineBefore = null, string? Sort = null)
{
    public const string MyDeals = "me";
    public const string OpenDeals = "open";
    public const string ClosedDeals = "closed";

    public const string SortProbability = "probability";
    public const string SortStage = "stage";
    public const string SortDeadline = "deadline";
    public const string SortCreated = "created";

    public static readonly string[] SortOptions = [SortCreated, SortProbability, SortStage, SortDeadline];

    public bool IsEmpty => string.IsNullOrEmpty(Owner) && string.IsNullOrEmpty(Stage) && MinProbability == null && DeadlineBefore == null;
}
