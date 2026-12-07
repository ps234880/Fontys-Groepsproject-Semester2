namespace Dashboard_Sales_Dev.Logic.Models;

public record StatisticRow(string Label, int Count, int Percent);

public record DealStatistics(
    int TotalDeals,
    int OpenDeals,
    int RequirementsInScope,
    int WeightedValueInEuros,
    int OpenValueInEuros,
    List<StatisticRow> EffortShare,
    List<StatisticRow> DealsPerStage);
