using Dashboard_Sales_Dev.Logic.Models;

namespace Dashboard_Sales_Dev.Logic.Services;

public class StatisticsService
{
    private readonly DealService _dealService;

    public StatisticsService(DealService dealService)
    {
        _dealService = dealService;
    }

    public DealStatistics Get()
    {
        List<Deal> deals = _dealService.GetAll();
        List<Deal> open = deals.Where(_dealService.IsOpen).ToList();

        string[] levels = [.. DealService.EffortLevels, "Not yet assessed"];
        int[] counts = new int[levels.Length];
        int inScope = 0;
        int openValueCents = 0;
        double weightedCents = 0;

        foreach (Deal deal in open)
        {
            foreach (DealScopeItem item in _dealService.GetScopeItems(deal.Id).Where(item => item.InScope))
            {
                inScope++;
                int index = item.EffortLevel == null ? levels.Length - 1 : Array.IndexOf(levels, item.EffortLevel);
                counts[index < 0 ? levels.Length - 1 : index]++;
            }

            int value = _dealService.GetTotalPriceInCents(_dealService.GetModules(deal.Id));
            openValueCents += value;
            weightedCents += value * deal.Probability / 100.0;
        }

        List<StatisticRow> effort = levels
            .Select((label, i) => new StatisticRow(label, counts[i], inScope == 0 ? 0 : (int)Math.Round(counts[i] * 100.0 / inScope)))
            .ToList();

        List<StatisticRow> stages = _dealService.GetStatuses()
            .Select(status => deals.Count(deal => deal.StatusId == status.Id))
            .Zip(_dealService.GetStatuses(), (count, status) => new StatisticRow(status.Name, count, deals.Count == 0 ? 0 : (int)Math.Round(count * 100.0 / deals.Count)))
            .ToList();

        return new DealStatistics(deals.Count, open.Count, inScope, (int)(weightedCents / 100), openValueCents / 100, effort, stages);
    }
}
