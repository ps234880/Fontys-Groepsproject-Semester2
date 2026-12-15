using Dashboard_Sales_Dev.Logic.Interfaces;
using Dashboard_Sales_Dev.Logic.Models;
using Dashboard_Sales_Dev.Logic.Services;
using NSubstitute;

namespace Dashboard_Sales_Dev.Tests;

public class DealServiceTests
{
    private readonly IDealRepository _deals = Substitute.For<IDealRepository>();
    private readonly IClientRepository _clients = Substitute.For<IClientRepository>();
    private readonly IEmployeeRepository _employees = Substitute.For<IEmployeeRepository>();
    private readonly IStatusRepository _statuses = Substitute.For<IStatusRepository>();
    private readonly IModuleRepository _modules = Substitute.For<IModuleRepository>();
    private readonly DealService _service;

    public DealServiceTests()
    {
        _service = new DealService(_deals, _clients, _employees, _statuses, _modules);
    }

    private static Deal MakeDeal(int id = 1, string status = "In progress", int probability = 50, int ownerId = 1, int statusId = 2, int daysFromNow = 30, int createdDaysAgo = 0)
    {
        return new Deal
        {
            Id = id,
            EmployeeId = ownerId,
            StatusId = statusId,
            StatusName = status,
            Probability = probability,
            Title = "Deal " + id,
            EstimatedDate = DateTime.Today.AddDays(daysFromNow),
            CreatedAt = DateTime.Today.AddDays(-createdDaysAgo)
        };
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task ChangeProbability_OutsideRange_Throws(int probability)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ChangeProbabilityAsync(1, probability));
        await _deals.DidNotReceiveWithAnyArgs().UpdateProbabilityAsync(default, default);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public async Task ChangeProbability_OnTheLimits_Saves(int probability)
    {
        await _service.ChangeProbabilityAsync(1, probability);
        await _deals.Received(1).UpdateProbabilityAsync(1, probability);
    }

    [Fact]
    public async Task AddGoal_Empty_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddGoalAsync(1, "   "));
    }

    [Fact]
    public async Task AddGoal_TooLong_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.AddGoalAsync(1, new string('a', DealService.MaxDescriptionLength + 1)));
    }

    [Fact]
    public async Task AddGoal_Valid_IsTrimmed()
    {
        await _service.AddGoalAsync(1, "  Fewer calls  ");
        await _deals.Received(1).AddGoalAsync(1, "Fewer calls");
    }

    [Fact]
    public async Task SetScopeEffort_UnknownLevel_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SetScopeEffortAsync(1, 1, "Easy"));
    }

    [Fact]
    public async Task SetScopeEffort_Empty_ClearsTheLevel()
    {
        await _service.SetScopeEffortAsync(1, 5, " ");
        await _deals.Received(1).UpdateScopeEffortAsync(1, 5, null);
    }

    [Theory]
    [InlineData("Ready out-of-the-box")]
    [InlineData("Minor tweak")]
    [InlineData("Custom build required")]
    public async Task SetScopeEffort_KnownLevel_Saves(string level)
    {
        await _service.SetScopeEffortAsync(1, 5, level);
        await _deals.Received(1).UpdateScopeEffortAsync(1, 5, level);
    }

    [Fact]
    public async Task ChangeStatus_UnknownStage_Throws()
    {
        _statuses.GetById(99).Returns((Status?)null);
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ChangeStatusAsync(1, 99));
        await _deals.DidNotReceiveWithAnyArgs().UpdateStatusAsync(default, default);
    }

    [Theory]
    [InlineData("Sales")]
    [InlineData("Development")]
    [InlineData("Customer")]
    public async Task ChangeWaitingOn_KnownParty_Saves(string party)
    {
        await _service.ChangeWaitingOnAsync(1, party);
        await _deals.Received(1).UpdateWaitingOnAsync(1, party);
    }

    [Fact]
    public async Task ChangeWaitingOn_Empty_MeansNobody()
    {
        await _service.ChangeWaitingOnAsync(1, "");
        await _deals.Received(1).UpdateWaitingOnAsync(1, null);
    }

    [Fact]
    public async Task ChangeWaitingOn_Unknown_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.ChangeWaitingOnAsync(1, "Management"));
    }

    [Fact]
    public async Task FlagUnfeasible_WithoutNote_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.FlagUnfeasibleAsync(1, "  ", "Use a plugin"));
    }

    [Fact]
    public async Task FlagUnfeasible_TooLongProposal_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.FlagUnfeasibleAsync(1, "No", new string('x', DealService.MaxFeasibilityLength + 1)));
    }

    [Fact]
    public async Task FlagUnfeasible_Valid_SavesTrimmedNoteAndProposal()
    {
        await _service.FlagUnfeasibleAsync(1, " Too big ", " Split it ");
        await _deals.Received(1).UpdateFeasibilityAsync(1, "Too big", "Split it");
    }

    [Fact]
    public async Task FlagUnfeasible_EmptyProposal_IsStoredAsNull()
    {
        await _service.FlagUnfeasibleAsync(1, "Too big", " ");
        await _deals.Received(1).UpdateFeasibilityAsync(1, "Too big", null);
    }

    [Fact]
    public async Task ClearUnfeasible_RemovesNoteAndProposal()
    {
        await _service.ClearUnfeasibleAsync(1);
        await _deals.Received(1).UpdateFeasibilityAsync(1, null, null);
    }

    [Fact]
    public async Task Accept_NewDeveloper_JoinsTheTeamAndDealWaitsForDevelopment()
    {
        Deal deal = MakeDeal(ownerId: 1);
        _deals.GetTeamMembers(deal.Id).Returns(new List<Employee>());

        await _service.AcceptAsync(deal, 7);

        await _deals.Received(1).AddTeamMemberAsync(deal.Id, 7);
        await _deals.Received(1).UpdateWaitingOnAsync(deal.Id, "Development");
    }

    [Fact]
    public async Task Accept_DeveloperAlreadyInTeam_IsNotAddedTwice()
    {
        Deal deal = MakeDeal(ownerId: 1);
        _deals.GetTeamMembers(deal.Id).Returns(new List<Employee> { new() { Id = 7 } });

        await _service.AcceptAsync(deal, 7);

        await _deals.DidNotReceiveWithAnyArgs().AddTeamMemberAsync(default, default);
        await _deals.Received(1).UpdateWaitingOnAsync(deal.Id, "Development");
    }

    [Fact]
    public void IsOpen_WonAndLost_AreClosed()
    {
        Assert.False(_service.IsOpen(MakeDeal(status: "Won")));
        Assert.False(_service.IsOpen(MakeDeal(status: "Lost")));
        Assert.True(_service.IsOpen(MakeDeal(status: "New")));
        Assert.True(_service.IsOpen(MakeDeal(status: "In progress")));
    }

    [Fact]
    public void EnsureNotFinal_FinalDeal_Throws()
    {
        Assert.Throws<ArgumentException>(() => _service.EnsureNotFinal(MakeDeal(status: "Won")));
    }

    [Fact]
    public void EnsureNotFinal_OpenDeal_DoesNotThrow()
    {
        _service.EnsureNotFinal(MakeDeal(status: "In progress"));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("   ", null)]
    [InlineData("  Visitors ask questions  ", "Visitors ask questions")]
    public void CleanUseCases_TrimsAndTurnsEmptyIntoNull(string? input, string? expected)
    {
        Assert.Equal(expected, DealService.CleanUseCases(input));
    }

    [Fact]
    public void CleanUseCases_TooLong_Throws()
    {
        Assert.Throws<ArgumentException>(() => DealService.CleanUseCases(new string('a', DealService.MaxFeasibilityLength + 1)));
    }

    [Fact]
    public async Task UpdateDetails_FinalDeal_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDetailsAsync(MakeDeal(status: "Lost"), "Title", DateTime.Today, 1, null));
    }

    [Fact]
    public async Task UpdateDetails_OwnerIsNotSales_Throws()
    {
        _employees.GetById(5).Returns(new Employee { Id = 5, RoleName = "Development" });
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDetailsAsync(MakeDeal(), "Title", DateTime.Today, 5, null));
    }

    [Fact]
    public async Task UpdateDetails_EmptyTitle_Throws()
    {
        _employees.GetById(1).Returns(new Employee { Id = 1, RoleName = "Sales" });
        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateDetailsAsync(MakeDeal(), " ", DateTime.Today, 1, null));
    }

    [Fact]
    public async Task UpdateDetails_Valid_SavesTrimmedValues()
    {
        _employees.GetById(1).Returns(new Employee { Id = 1, RoleName = "Sales" });
        DateTime date = new(2027, 2, 1, 14, 30, 0);

        await _service.UpdateDetailsAsync(MakeDeal(id: 4), "  New name ", date, 1, " Use case ");

        await _deals.Received(1).UpdateDetailsAsync(4, "New name", date.Date, 1, "Use case");
    }

    [Fact]
    public void Filter_MyDeals_ReturnsOnlyDealsOfTheEmployee()
    {
        List<Deal> deals = [MakeDeal(1, ownerId: 1), MakeDeal(2, ownerId: 2)];
        List<Deal> result = _service.Filter(deals, new DealFilter(DealFilter.MyDeals, null), 2);
        Assert.Equal([2], result.Select(d => d.Id));
    }

    [Fact]
    public void Filter_OpenDeals_ExcludesWonAndLost()
    {
        List<Deal> deals = [MakeDeal(1, "New"), MakeDeal(2, "Won"), MakeDeal(3, "Lost"), MakeDeal(4, "In progress")];
        List<Deal> result = _service.Filter(deals, new DealFilter(null, DealFilter.OpenDeals), 1);
        Assert.Equal([1, 4], result.Select(d => d.Id).OrderBy(i => i));
    }

    [Fact]
    public void Filter_ClosedDeals_ReturnsWonAndLost()
    {
        List<Deal> deals = [MakeDeal(1, "New"), MakeDeal(2, "Won"), MakeDeal(3, "Lost")];
        List<Deal> result = _service.Filter(deals, new DealFilter(null, DealFilter.ClosedDeals), 1);
        Assert.Equal([2, 3], result.Select(d => d.Id).OrderBy(i => i));
    }

    [Fact]
    public void Filter_MinimumProbability_KeepsDealsAtOrAboveIt()
    {
        List<Deal> deals = [MakeDeal(1, probability: 20), MakeDeal(2, probability: 50), MakeDeal(3, probability: 80)];
        List<Deal> result = _service.Filter(deals, new DealFilter(null, null, MinProbability: 50), 1);
        Assert.Equal([2, 3], result.Select(d => d.Id).OrderBy(i => i));
    }

    [Fact]
    public void Filter_MinimumProbabilityOutsideRange_Throws()
    {
        Assert.Throws<ArgumentException>(() => _service.Filter([MakeDeal()], new DealFilter(null, null, MinProbability: 150), 1));
    }

    [Fact]
    public void Filter_DeadlineBefore_IncludesTheDateItself()
    {
        DateTime limit = DateTime.Today.AddDays(10);
        List<Deal> deals = [MakeDeal(1, daysFromNow: 5), MakeDeal(2, daysFromNow: 10), MakeDeal(3, daysFromNow: 11)];
        List<Deal> result = _service.Filter(deals, new DealFilter(null, null, DeadlineBefore: limit), 1);
        Assert.Equal([1, 2], result.Select(d => d.Id).OrderBy(i => i));
    }

    [Fact]
    public void Filter_InvalidOwner_Throws()
    {
        Assert.Throws<ArgumentException>(() => _service.Filter([MakeDeal()], new DealFilter("abc", null), 1));
    }

    [Fact]
    public void Sort_Probability_HighestFirst()
    {
        List<Deal> deals = [MakeDeal(1, probability: 20), MakeDeal(2, probability: 90), MakeDeal(3, probability: 50)];
        Assert.Equal([2, 3, 1], _service.Sort(deals, DealFilter.SortProbability).Select(d => d.Id));
    }

    [Fact]
    public void Sort_Deadline_EarliestFirst()
    {
        List<Deal> deals = [MakeDeal(1, daysFromNow: 30), MakeDeal(2, daysFromNow: 5), MakeDeal(3, daysFromNow: 15)];
        Assert.Equal([2, 3, 1], _service.Sort(deals, DealFilter.SortDeadline).Select(d => d.Id));
    }

    [Fact]
    public void Sort_Default_NewestFirst()
    {
        List<Deal> deals = [MakeDeal(1, createdDaysAgo: 10), MakeDeal(2, createdDaysAgo: 1), MakeDeal(3, createdDaysAgo: 5)];
        Assert.Equal([2, 3, 1], _service.Sort(deals, null).Select(d => d.Id));
    }

    [Fact]
    public void Sort_Unknown_Throws()
    {
        Assert.Throws<ArgumentException>(() => _service.Sort([MakeDeal()], "colour").ToList());
    }

    [Fact]
    public void Totals_UseTheDealValuesAndFallBackToTheModuleStandard()
    {
        List<DealModule> modules =
        [
            new() { ProductionTimeInWeeks = 3, DealPriceInCents = 150000 },
            new() { ProductionTimeInWeeks = 4, DealProductionTimeInWeeks = 6, DealPriceInCents = 50000 },
            new() { ProductionTimeInWeeks = 2 }
        ];

        Assert.Equal(200000, _service.GetTotalPriceInCents(modules));
        Assert.Equal(11, _service.GetProductionTimeInWeeks(modules));
    }

    [Fact]
    public void EarliestDelivery_IsTodayPlusTheProductionWeeks()
    {
        List<DealModule> modules = [new() { ProductionTimeInWeeks = 2 }, new() { ProductionTimeInWeeks = 1 }];
        DateTime today = new(2026, 12, 7);
        Assert.Equal(new DateTime(2026, 12, 28), _service.GetEarliestDeliveryDate(modules, today));
    }
}
