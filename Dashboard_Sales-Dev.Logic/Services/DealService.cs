using System.ComponentModel.DataAnnotations;
using Dashboard_Sales_Dev.Logic.Interfaces;
using Dashboard_Sales_Dev.Logic.Models;

namespace Dashboard_Sales_Dev.Logic.Services;

public class DealService
{
    public const string NewStatus = "New";
    public const string WonStatus = "Won";
    public const string LostStatus = "Lost";

    private readonly IDealRepository _dealRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IStatusRepository _statusRepository;
    private readonly IModuleRepository _moduleRepository;

    public DealService(IDealRepository dealRepository, IClientRepository clientRepository,
        IEmployeeRepository employeeRepository, IStatusRepository statusRepository, IModuleRepository moduleRepository)
    {
        _dealRepository = dealRepository;
        _clientRepository = clientRepository;
        _employeeRepository = employeeRepository;
        _statusRepository = statusRepository;
        _moduleRepository = moduleRepository;
    }

    public List<Deal> GetAll()
    {
        return _dealRepository.GetAll();
    }

    public Deal? GetById(int id)
    {
        return _dealRepository.GetById(id);
    }

    public const int MaxDescriptionLength = 255;

    public async Task<int> CreateWithNewClientAsync(Client client, Deal deal, List<string> goals, List<DealScopeItem> scopeItems)
    {
        (List<string> cleanGoals, List<DealScopeItem> cleanScopeItems) = CleanGoalsAndScope(goals, scopeItems);
        CleanNewClient(client);
        int statusId = GetStatusIdForNewDeal(deal);
        deal.UseCases = CleanUseCases(deal.UseCases);

        deal.ClientId = await _clientRepository.AddClientAsync(client);
        deal.StatusId = statusId;

        return await _dealRepository.AddDealAsync(deal, cleanGoals, cleanScopeItems);
    }

    public async Task<int> CreateWithExistingClientAsync(int clientId, Deal deal, List<string> goals, List<DealScopeItem> scopeItems)
    {
        if (_clientRepository.GetById(clientId) == null)
        {
            throw new ArgumentException($"Customer {clientId} does not exist. Choose another customer.");
        }

        (List<string> cleanGoals, List<DealScopeItem> cleanScopeItems) = CleanGoalsAndScope(goals, scopeItems);

        deal.ClientId = clientId;
        deal.StatusId = GetStatusIdForNewDeal(deal);
        deal.UseCases = CleanUseCases(deal.UseCases);

        return await _dealRepository.AddDealAsync(deal, cleanGoals, cleanScopeItems);
    }

    private static void CleanNewClient(Client client)
    {
        client.CompanyName = (client.CompanyName ?? string.Empty).Trim();
        client.FirstName = (client.FirstName ?? string.Empty).Trim();
        client.LastName = (client.LastName ?? string.Empty).Trim();
        client.Email = (client.Email ?? string.Empty).Trim();
        client.PhoneNumber = (client.PhoneNumber ?? string.Empty).Trim();

        if (client.CompanyName.Length == 0)
        {
            throw new ArgumentException("Enter a company name.");
        }

        if (client.FirstName.Length == 0)
        {
            throw new ArgumentException("Enter the first name of the contact person.");
        }
    }

    public List<Client> GetAllClients()
    {
        return _clientRepository.GetAll()
            .OrderBy(client => client.CompanyName)
            .ThenBy(client => client.LastName)
            .ToList();
    }

    private (List<string>, List<DealScopeItem>) CleanGoalsAndScope(List<string> goals, List<DealScopeItem> scopeItems)
    {
        List<string> cleanGoals = goals.Select(goal => CleanDescription(goal, "goal")).ToList();
        List<DealScopeItem> cleanScopeItems = scopeItems
            .Select(item => new DealScopeItem { Description = CleanDescription(item.Description, "scope item"), InScope = item.InScope })
            .ToList();

        if (cleanGoals.Count == 0)
        {
            throw new ArgumentException("Add at least one goal for the project.");
        }

        return (cleanGoals, cleanScopeItems);
    }

    private int GetStatusIdForNewDeal(Deal deal)
    {
        if (deal.Probability < MinProbability || deal.Probability > MaxProbability)
        {
            throw new ArgumentException($"The probability must be between {MinProbability} and {MaxProbability} percent.");
        }

        Employee? owner = _employeeRepository.GetById(deal.EmployeeId);

        if (owner == null || owner.RoleName != EmployeeService.SalesRole)
        {
            throw new ArgumentException("The owner of a deal must be a Sales employee.");
        }

        Status? newStatus = _statusRepository.GetByName(NewStatus);

        if (newStatus == null)
        {
            throw new InvalidOperationException($"The status '{NewStatus}' is missing from the database.");
        }

        return newStatus.Id;
    }

    public List<DealGoal> GetGoals(int dealId)
    {
        return _dealRepository.GetGoals(dealId);
    }

    public Task AddGoalAsync(int dealId, string? description)
    {
        return _dealRepository.AddGoalAsync(dealId, CleanDescription(description, "goal"));
    }

    public Task RemoveGoalAsync(int dealId, int goalId)
    {
        return _dealRepository.RemoveGoalAsync(dealId, goalId);
    }

    public List<DealScopeItem> GetScopeItems(int dealId)
    {
        return _dealRepository.GetScopeItems(dealId);
    }

    public static readonly string[] Priorities = ["High", "Medium", "Low"];
    public const int MaxClientWordsLength = 1000;

    public Task AddScopeItemAsync(int dealId, string? description, bool inScope, string? clientWords = null, string? priority = null)
    {
        DealScopeItem item = CleanScopeItem(description, clientWords, priority, inScope);

        return _dealRepository.AddScopeItemAsync(dealId, item);
    }

    public async Task UpdateScopeItemAsync(Deal deal, int itemId, string? description, string? clientWords, string? priority)
    {
        EnsureNotFinal(deal);

        DealScopeItem? current = GetScopeItems(deal.Id).FirstOrDefault(item => item.Id == itemId);

        if (current == null)
        {
            throw new ArgumentException("This scope item does not belong to the deal.");
        }

        DealScopeItem item = CleanScopeItem(description, clientWords, priority, current.InScope);
        item.Id = itemId;

        await _dealRepository.UpdateScopeDetailsAsync(deal.Id, item);
    }

    private static DealScopeItem CleanScopeItem(string? description, string? clientWords, string? priority, bool inScope)
    {
        string? words = string.IsNullOrWhiteSpace(clientWords) ? null : clientWords.Trim();

        if (words != null && words.Length > MaxClientWordsLength)
        {
            throw new ArgumentException($"Keep the client's words under {MaxClientWordsLength} characters.");
        }

        string level = string.IsNullOrWhiteSpace(priority) ? "Medium" : priority.Trim();

        if (!Priorities.Contains(level))
        {
            throw new ArgumentException($"'{priority}' is not a priority. Choose {string.Join(", ", Priorities)}.");
        }

        return new DealScopeItem
        {
            Description = CleanDescription(description, "scope item"),
            ClientWords = words,
            Priority = level,
            InScope = inScope
        };
    }

    public async Task LinkModuleToScopeItemAsync(int dealId, int itemId, int moduleId)
    {
        if (!GetScopeItems(dealId).Any(item => item.Id == itemId))
        {
            throw new ArgumentException("Choose a requirement of this deal.");
        }

        if (_moduleRepository.GetById(moduleId) == null)
        {
            throw new ArgumentException("Choose a module from the library.");
        }

        await LinkModuleAsync(dealId, moduleId);
        await _dealRepository.AddScopeModuleAsync(itemId, moduleId);
    }

    public Task UnlinkModuleFromScopeItemAsync(int dealId, int itemId, int moduleId)
    {
        return _dealRepository.RemoveScopeModuleAsync(dealId, itemId, moduleId);
    }

    public Task SetScopeItemInScopeAsync(int dealId, int itemId, bool inScope)
    {
        return _dealRepository.UpdateScopeItemAsync(dealId, itemId, inScope);
    }

    public const int MinProbability = 0;
    public const int MaxProbability = 100;

    public static readonly string[] EffortLevels = ["Ready out-of-the-box", "Minor tweak", "Custom build required"];

    public Task ChangeProbabilityAsync(int dealId, int probability)
    {
        if (probability < MinProbability || probability > MaxProbability)
        {
            throw new ArgumentException($"The probability must be between {MinProbability} and {MaxProbability} percent.");
        }

        return _dealRepository.UpdateProbabilityAsync(dealId, probability);
    }

    public Task SetScopeEffortAsync(int dealId, int itemId, string? effortLevel)
    {
        string? level = string.IsNullOrWhiteSpace(effortLevel) ? null : effortLevel;

        if (level != null && !EffortLevels.Contains(level))
        {
            throw new ArgumentException($"'{effortLevel}' is not an effort level. Choose {string.Join(", ", EffortLevels)}.");
        }

        return _dealRepository.UpdateScopeEffortAsync(dealId, itemId, level);
    }

    public Task RemoveScopeItemAsync(int dealId, int itemId)
    {
        return _dealRepository.RemoveScopeItemAsync(dealId, itemId);
    }

    private static string CleanDescription(string? description, string kind)
    {
        string trimmed = (description ?? string.Empty).Trim();

        if (trimmed.Length == 0)
        {
            throw new ArgumentException($"Describe the {kind}.");
        }

        if (trimmed.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Keep each {kind} under {MaxDescriptionLength} characters. This one has {trimmed.Length}: '{trimmed[..40]}...'");
        }

        return trimmed;
    }

    public async Task CreateContactAsync(int dealId, Client contact)
    {
        int clientId = await _clientRepository.AddClientAsync(contact);
        await _dealRepository.AddClientAsync(dealId, clientId);
    }

    public List<Status> GetStatuses()
    {
        return _statusRepository.GetAll();
    }

    public async Task ChangeStatusAsync(int dealId, int statusId)
    {
        if (_statusRepository.GetById(statusId) == null)
        {
            throw new ArgumentException("Choose a valid stage for this deal.");
        }

        await _dealRepository.UpdateStatusAsync(dealId, statusId);
    }

    public const string CustomerParty = "Customer";

    public static readonly string[] WaitingOnParties = [EmployeeService.SalesRole, EmployeeService.DevelopmentRole, CustomerParty];

    public async Task ChangeWaitingOnAsync(int dealId, string? party)
    {
        string? waitingOn = string.IsNullOrWhiteSpace(party) ? null : party;

        if (waitingOn != null && !WaitingOnParties.Contains(waitingOn))
        {
            throw new ArgumentException($"'{party}' is not someone a deal can wait for. Choose Sales, Development or Customer.");
        }

        await _dealRepository.UpdateWaitingOnAsync(dealId, waitingOn);
    }

    public const int MaxFeasibilityLength = 1000;

    public async Task FlagUnfeasibleAsync(int dealId, string? note, string? proposal)
    {
        string cleanNote = (note ?? string.Empty).Trim();
        string? cleanProposal = string.IsNullOrWhiteSpace(proposal) ? null : proposal.Trim();

        if (cleanNote.Length == 0)
        {
            throw new ArgumentException("Explain why the deal is not feasible.");
        }

        if (cleanNote.Length > MaxFeasibilityLength || (cleanProposal?.Length ?? 0) > MaxFeasibilityLength)
        {
            throw new ArgumentException($"The note and the proposal can be at most {MaxFeasibilityLength} characters.");
        }

        await _dealRepository.UpdateFeasibilityAsync(dealId, cleanNote, cleanProposal);
    }

    public Task ClearUnfeasibleAsync(int dealId)
    {
        return _dealRepository.UpdateFeasibilityAsync(dealId, null, null);
    }

    public async Task AcceptAsync(Deal deal, int employeeId)
    {
        if (employeeId != deal.EmployeeId && !GetTeamMembers(deal.Id).Any(member => member.Id == employeeId))
        {
            await _dealRepository.AddTeamMemberAsync(deal.Id, employeeId);
        }

        await _dealRepository.UpdateWaitingOnAsync(deal.Id, EmployeeService.DevelopmentRole);
    }

    public List<Deal> Filter(List<Deal> deals, DealFilter filter, int currentEmployeeId)
    {
        IEnumerable<Deal> result = deals;

        if (filter.Owner == DealFilter.MyDeals)
        {
            result = result.Where(deal => deal.EmployeeId == currentEmployeeId);
        }
        else if (!string.IsNullOrEmpty(filter.Owner))
        {
            if (!int.TryParse(filter.Owner, out int ownerId))
            {
                throw new ArgumentException($"'{filter.Owner}' is not a valid owner filter.");
            }

            result = result.Where(deal => deal.EmployeeId == ownerId);
        }

        if (filter.Stage == DealFilter.OpenDeals)
        {
            result = result.Where(IsOpen);
        }
        else if (filter.Stage == DealFilter.ClosedDeals)
        {
            result = result.Where(deal => !IsOpen(deal));
        }
        else if (!string.IsNullOrEmpty(filter.Stage))
        {
            if (!int.TryParse(filter.Stage, out int statusId))
            {
                throw new ArgumentException($"'{filter.Stage}' is not a valid stage filter.");
            }

            result = result.Where(deal => deal.StatusId == statusId);
        }

        if (filter.MinProbability != null)
        {
            if (filter.MinProbability < MinProbability || filter.MinProbability > MaxProbability)
            {
                throw new ArgumentException($"The minimum probability must be between {MinProbability} and {MaxProbability} percent.");
            }

            result = result.Where(deal => deal.Probability >= filter.MinProbability);
        }

        if (filter.DeadlineBefore != null)
        {
            result = result.Where(deal => deal.EstimatedDate.Date <= filter.DeadlineBefore.Value.Date);
        }

        return Sort(result, filter.Sort).ToList();
    }

    public IEnumerable<Deal> Sort(IEnumerable<Deal> deals, string? sort)
    {
        return sort switch
        {
            null or "" or DealFilter.SortCreated => deals.OrderByDescending(deal => deal.CreatedAt),
            DealFilter.SortProbability => deals.OrderByDescending(deal => deal.Probability).ThenBy(deal => deal.EstimatedDate),
            DealFilter.SortStage => deals.OrderBy(deal => deal.StatusId).ThenBy(deal => deal.EstimatedDate),
            DealFilter.SortDeadline => deals.OrderBy(deal => deal.EstimatedDate),
            _ => throw new ArgumentException($"'{sort}' is not a way to sort deals. Choose probability, stage, deadline or created.")
        };
    }

    public bool IsOpen(Deal deal)
    {
        return deal.StatusName != WonStatus && deal.StatusName != LostStatus;
    }

    public bool IsFinal(Deal deal)
    {
        return !IsOpen(deal);
    }

    public void EnsureNotFinal(Deal deal)
    {
        if (IsFinal(deal))
        {
            throw new ArgumentException($"This deal is {deal.StatusName} and final. Change the stage back to In progress to make changes.");
        }
    }

    public static string? CleanUseCases(string? useCases)
    {
        string clean = (useCases ?? string.Empty).Trim();

        if (clean.Length > MaxFeasibilityLength)
        {
            throw new ArgumentException($"The use cases can be at most {MaxFeasibilityLength} characters.");
        }

        return clean.Length == 0 ? null : clean;
    }

    public async Task UpdateDetailsAsync(Deal deal, string? title, DateTime estimatedDate, int ownerId, string? useCases)
    {
        EnsureNotFinal(deal);

        string cleanTitle = (title ?? string.Empty).Trim();

        if (cleanTitle.Length == 0 || cleanTitle.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Enter a project name of 1 to {MaxDescriptionLength} characters.");
        }

        if (estimatedDate == default)
        {
            throw new ArgumentException("Choose an estimated date.");
        }

        Employee? owner = _employeeRepository.GetById(ownerId);

        if (owner == null || owner.RoleName != EmployeeService.SalesRole)
        {
            throw new ArgumentException("The owner of a deal must be a Sales employee.");
        }

        await _dealRepository.UpdateDetailsAsync(deal.Id, cleanTitle, estimatedDate.Date, ownerId, CleanUseCases(useCases));
    }

    public async Task DeleteAsync(Deal deal)
    {
        EnsureNotFinal(deal);
        await _dealRepository.DeleteAsync(deal.Id);
    }

    public List<DealOverview> GetOpenDealOverviews(DateTime today)
    {
        List<DealOverview> overviews = new List<DealOverview>();

        foreach (Deal deal in GetAll().Where(IsOpen))
        {
            List<DealModule> modules = GetModules(deal.Id);
            DealProgress progress = DealProgress.OnTrack;

            if (modules.Count == 0)
            {
                progress = DealProgress.NoModules;
            }
            else if (deal.EstimatedDate.Date < GetEarliestDeliveryDate(modules, today))
            {
                progress = DealProgress.DateTooEarly;
            }

            overviews.Add(new DealOverview(deal, modules.Count, GetProductionTimeInWeeks(modules), progress));
        }

        return overviews;
    }

    public List<DeliveryTimelineItem> GetDeliveryTimeline(DateTime today)
    {
        List<DeliveryTimelineItem> items = new List<DeliveryTimelineItem>();

        foreach (Deal deal in GetAll().Where(IsOpen))
        {
            List<DealModule> modules = GetModules(deal.Id);
            List<DealScopeItem> scope = GetScopeItems(deal.Id).Where(item => item.InScope).ToList();
            DateTime earliest = GetEarliestDeliveryDate(modules, today);
            DateTime expected = modules.Count > 0 && earliest > deal.EstimatedDate.Date ? earliest : deal.EstimatedDate.Date;

            items.Add(new DeliveryTimelineItem(
                deal,
                expected,
                GetProductionTimeInWeeks(modules),
                scope.Count(item => item.EffortLevel == EffortLevels[0]),
                scope.Count(item => item.EffortLevel == EffortLevels[1]),
                scope.Count(item => item.EffortLevel == EffortLevels[2]),
                scope.Count(item => item.EffortLevel == null)));
        }

        return items.OrderBy(item => item.ExpectedDelivery).ThenByDescending(item => item.Deal.Probability).ToList();
    }

    public List<DealModule> GetModules(int dealId)
    {
        return _dealRepository.GetModules(dealId);
    }

    public async Task LinkModuleAsync(int dealId, int moduleId)
    {
        bool alreadyLinked = GetModules(dealId).Any(module => module.Id == moduleId);

        if (alreadyLinked)
        {
            return;
        }

        await _dealRepository.AddModuleAsync(dealId, moduleId);
    }

    public Task UnlinkModuleAsync(int dealId, int moduleId)
    {
        return _dealRepository.RemoveModuleAsync(dealId, moduleId);
    }

    public const int MaxDealProductionTimeInWeeks = 520;

    public async Task UpdateDealModuleAsync(int dealId, int moduleId, int? priceInEuros, int? productionTimeInWeeks)
    {
        if (priceInEuros < 0 || priceInEuros > int.MaxValue / 100)
        {
            throw new ArgumentException($"Enter a deal price between 0 and {int.MaxValue / 100} euros.");
        }

        if (productionTimeInWeeks < 1 || productionTimeInWeeks > MaxDealProductionTimeInWeeks)
        {
            throw new ArgumentException($"Enter a production time between 1 and {MaxDealProductionTimeInWeeks} weeks.");
        }

        if (!GetModules(dealId).Any(module => module.Id == moduleId))
        {
            throw new ArgumentException("This module is not linked to the deal.");
        }

        await _dealRepository.UpdateDealModuleAsync(dealId, moduleId, priceInEuros * 100, productionTimeInWeeks);
    }

    public async Task<int> CreateModuleForDealAsync(int dealId, Module module)
    {
        module.Name = (module.Name ?? string.Empty).Trim();
        module.Description = (module.Description ?? string.Empty).Trim();

        List<ValidationResult> errors = new List<ValidationResult>();

        if (!Validator.TryValidateObject(module, new ValidationContext(module), errors, validateAllProperties: true))
        {
            throw new ArgumentException(string.Join(" ", errors.Select(error => error.ErrorMessage)));
        }

        int moduleId = await _moduleRepository.AddModuleAsync(module);
        await _dealRepository.AddModuleAsync(dealId, moduleId);

        return moduleId;
    }

    public int GetTotalPriceInCents(IEnumerable<DealModule> modules)
    {
        return modules.Sum(module => module.FinalPriceInCents);
    }

    public int GetProductionTimeInWeeks(IEnumerable<DealModule> modules)
    {
        return modules.Sum(module => module.FinalProductionTimeInWeeks);
    }

    public DateTime GetEarliestDeliveryDate(IEnumerable<DealModule> modules, DateTime today)
    {
        return today.Date.AddDays(7 * GetProductionTimeInWeeks(modules));
    }

    public List<Client> GetContacts(int dealId)
    {
        return _dealRepository.GetClients(dealId);
    }

    public List<Client> GetAvailableContacts(Deal deal)
    {
        HashSet<int> linkedIds = GetContacts(deal.Id).Select(client => client.Id).ToHashSet();

        return _clientRepository.GetAll()
            .Where(client => client.Id != deal.ClientId && !linkedIds.Contains(client.Id))
            .OrderBy(client => client.CompanyName)
            .ThenBy(client => client.LastName)
            .ToList();
    }

    public async Task LinkContactAsync(Deal deal, int clientId)
    {
        if (clientId == deal.ClientId || GetContacts(deal.Id).Any(client => client.Id == clientId))
        {
            return;
        }

        await _dealRepository.AddClientAsync(deal.Id, clientId);
    }

    public Task UnlinkContactAsync(int dealId, int clientId)
    {
        return _dealRepository.RemoveClientAsync(dealId, clientId);
    }

    public async Task RemovePrimaryContactAsync(Deal deal)
    {
        Client? next = GetContacts(deal.Id).FirstOrDefault();

        if (next == null)
        {
            return;
        }

        await _dealRepository.ReplacePrimaryClientAsync(deal.Id, next.Id);
    }

    public List<Employee> GetTeamMembers(int dealId)
    {
        return _dealRepository.GetTeamMembers(dealId);
    }

    public List<Employee> GetAvailableTeamMembers(Deal deal)
    {
        HashSet<int> memberIds = GetTeamMembers(deal.Id).Select(employee => employee.Id).ToHashSet();

        return _employeeRepository.GetAll()
            .Where(employee => employee.Id != deal.EmployeeId && !memberIds.Contains(employee.Id))
            .ToList();
    }

    public async Task AddTeamMemberAsync(Deal deal, int employeeId)
    {
        if (employeeId <= 0)
        {
            throw new ArgumentException("Choose a colleague to add to the team.");
        }

        if (employeeId == deal.EmployeeId)
        {
            throw new ArgumentException("The owner is already part of the team.");
        }

        if (_employeeRepository.GetById(employeeId) == null)
        {
            throw new ArgumentException($"Employee {employeeId} does not exist. Choose another team member.");
        }

        await _dealRepository.AddTeamMemberAsync(deal.Id, employeeId);
    }

    public Task RemoveTeamMemberAsync(int dealId, int employeeId)
    {
        return _dealRepository.RemoveTeamMemberAsync(dealId, employeeId);
    }
}
