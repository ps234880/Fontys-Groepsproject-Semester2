using Dashboard_Sales_Dev.Authentication;
using Dashboard_Sales_Dev.Logic.Models;
using Customer = Dashboard_Sales_Dev.Logic.Models.Client;
using LibraryModule = Dashboard_Sales_Dev.Logic.Models.Module;
using Dashboard_Sales_Dev.Logic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Dashboard_Sales_Dev.Pages.Deals;

public class DetailModel : PageModel
{
    private readonly DealService _dealService;
    private readonly ModuleService _moduleService;
    private readonly CommentService _commentService;

    private readonly EmployeeService _employeeService;
    private readonly ActivityService _activityService;

    public DetailModel(DealService dealService, ModuleService moduleService, CommentService commentService, EmployeeService employeeService, ActivityService activityService)
    {
        _activityService = activityService;
        _dealService = dealService;
        _moduleService = moduleService;
        _commentService = commentService;
        _employeeService = employeeService;
    }

    public List<DealHistoryEntry> History { get; private set; } = new();

    private async Task LogAsync(Deal deal, string message, bool notifyAllDevelopment = false)
    {
        Employee? actor = _employeeService.GetAll().FirstOrDefault(employee => employee.Id == User.GetEmployeeId());

        if (actor != null)
        {
            await _activityService.RecordAsync(deal, actor, message, notifyAllDevelopment);
        }
    }

    public bool IsFinal => _dealService.IsFinal(Deal);
    public List<string> Priorities => DealService.Priorities.ToList();
    public List<SelectListItem> Owners { get; private set; } = new();
    public string? DetailsError { get; private set; }

    [BindProperty]
    public string? EditTitle { get; set; }

    [BindProperty]
    public string? EditUseCases { get; set; }

    [BindProperty]
    public DateTime EditEstimatedDate { get; set; }

    [BindProperty]
    public int EditOwnerId { get; set; }

    [BindProperty]
    public string? NewScopeClientWords { get; set; }

    [BindProperty]
    public string? NewScopePriority { get; set; }

    [BindProperty]
    public string? EditScopeDescription { get; set; }

    [BindProperty]
    public string? EditScopeClientWords { get; set; }

    [BindProperty]
    public string? EditScopePriority { get; set; }

    [BindProperty]
    public int ScopeModuleId { get; set; }

    private async Task<IActionResult> RunAsync(int id, Func<Deal, Task> action, Action<string> setError, bool notFinal = true, Func<bool>? allowed = null, string? log = null)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (allowed != null && !allowed())
        {
            return Forbid();
        }

        try
        {
            if (notFinal)
            {
                _dealService.EnsureNotFinal(deal);
            }

            await action(deal);

            if (log != null)
            {
                await LogAsync(deal, log);
            }
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            setError(exception.Message);
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    [BindProperty]
    public string? UnfeasibleNote { get; set; }

    [BindProperty]
    public string? AlternativeProposal { get; set; }

    public string? FeasibilityError { get; private set; }

    public bool IsTeamMember => Deal.EmployeeId == User.GetEmployeeId() || TeamMembers.Any(member => member.Id == User.GetEmployeeId());

    public Task<IActionResult> OnPostAcceptAsync(int id)
    {
        return RunAsync(id, deal => _dealService.AcceptAsync(deal, User.GetEmployeeId()),
            error => FeasibilityError = error, allowed: () => IsDevelopment, log: "accepted the deal for evaluation");
    }

    public Task<IActionResult> OnPostFlagUnfeasibleAsync(int id)
    {
        return RunAsync(id, _ => _dealService.FlagUnfeasibleAsync(id, UnfeasibleNote, AlternativeProposal),
            error => FeasibilityError = error, allowed: () => IsDevelopment, log: "marked the deal as not feasible");
    }

    public Task<IActionResult> OnPostClearUnfeasibleAsync(int id)
    {
        return RunAsync(id, _ => _dealService.ClearUnfeasibleAsync(id),
            error => FeasibilityError = error, allowed: () => IsDevelopment, log: "removed the not feasible mark");
    }

    public Task<IActionResult> OnPostEditDetailsAsync(int id)
    {
        return RunAsync(id, deal => _dealService.UpdateDetailsAsync(deal, EditTitle, EditEstimatedDate, EditOwnerId, EditUseCases),
            error => DetailsError = error, allowed: () => IsSales, log: "edited the deal details");
    }

    public async Task<IActionResult> OnPostDeleteDealAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (!IsSales)
        {
            return Forbid();
        }

        try
        {
            await _dealService.DeleteAsync(deal);
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            DetailsError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage("/Deals/Index");
    }

    public Task<IActionResult> OnPostEditScopeAsync(int id, int itemId)
    {
        return RunAsync(id, deal => _dealService.UpdateScopeItemAsync(deal, itemId, EditScopeDescription, EditScopeClientWords, EditScopePriority),
            error => ScopeError = error, log: "edited a requirement");
    }

    public Task<IActionResult> OnPostLinkScopeModuleAsync(int id, int itemId)
    {
        return RunAsync(id, _ => _dealService.LinkModuleToScopeItemAsync(id, itemId, ScopeModuleId),
            error => ScopeError = error, notFinal: false, allowed: () => IsDevelopment, log: "linked a module to a requirement");
    }

    public Task<IActionResult> OnPostUnlinkScopeModuleAsync(int id, int itemId, int moduleId)
    {
        return RunAsync(id, _ => _dealService.UnlinkModuleFromScopeItemAsync(id, itemId, moduleId),
            error => ScopeError = error, notFinal: false, allowed: () => IsDevelopment, log: "unlinked a module from a requirement");
    }

    public Deal Deal { get; private set; } = default!;
    public List<DealModule> LinkedModules { get; private set; } = new();
    public int TotalPriceInCents { get; private set; }
    public string? ModuleError { get; private set; }
    public string? NewModuleError { get; private set; }
    public List<SelectListItem> AvailableModules { get; private set; } = new();
    public List<SelectListItem> AllModules { get; private set; } = new();
    public List<Customer> Contacts { get; private set; } = new();
    public List<SelectListItem> AvailableContacts { get; private set; } = new();
    public List<SelectListItem> Statuses { get; private set; } = new();
    public string? StatusError { get; private set; }
    public List<SelectListItem> WaitingOnOptions { get; private set; } = new();
    public string? WaitingOnError { get; private set; }
    public string? ProbabilityError { get; private set; }
    public List<string> EffortLevels => DealService.EffortLevels.ToList();
    public bool IsSales => User.IsInRole(EmployeeService.SalesRole);
    public bool IsDevelopment => User.IsInRole(EmployeeService.DevelopmentRole);
    public int ProductionTimeInWeeks { get; private set; }
    public DateTime EarliestDeliveryDate { get; private set; }
    public bool EstimatedDateTooEarly { get; private set; }

    public List<Comment> Comments { get; private set; } = new();
    public string? CommentError { get; private set; }

    public string? NewContactError { get; private set; }

    public List<Employee> TeamMembers { get; private set; } = new();
    public List<SelectListItem> AvailableTeamMembers { get; private set; } = new();
    public string? TeamError { get; private set; }

    [BindProperty]
    public int TeamMemberId { get; set; }

    public List<DealGoal> Goals { get; private set; } = new();
    public List<DealScopeItem> ScopeItems { get; private set; } = new();
    public string? GoalError { get; private set; }
    public string? ScopeError { get; private set; }

    [BindProperty]
    public string? NewGoal { get; set; }

    [BindProperty]
    public string? NewScopeItem { get; set; }

    [BindProperty]
    public bool NewScopeInScope { get; set; } = true;

    [BindProperty]
    public int ModuleId { get; set; }

    [BindProperty]
    public int ContactId { get; set; }

    [BindProperty]
    public int? ModulePriceInEuros { get; set; }

    [BindProperty]
    public int? ModuleWeeks { get; set; }

    [BindProperty]
    public LibraryModule NewModule { get; set; } = new();

    [BindProperty]
    public int StatusId { get; set; }

    [BindProperty]
    public string? WaitingOn { get; set; }

    [BindProperty]
    public int Probability { get; set; }

    [BindProperty]
    public string? EffortLevel { get; set; }

    [BindProperty]
    public string? CommentMessage { get; set; }

    [BindProperty]
    public Customer NewContact { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        Deal = deal;
        LoadPage(id);

        return Page();
    }

    public async Task<IActionResult> OnPostStatusAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        try
        {
            await _dealService.ChangeStatusAsync(id, StatusId);
            await LogAsync(deal, $"moved the deal to {_dealService.GetStatuses().FirstOrDefault(status => status.Id == StatusId)?.Name ?? "a new stage"}");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            StatusError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostWaitingOnAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        try
        {
            await _dealService.ChangeWaitingOnAsync(id, WaitingOn);
            await LogAsync(deal, $"set whose turn it is to {WaitingOn}");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            WaitingOnError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostProbabilityAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (!IsSales)
        {
            return Forbid();
        }

        try
        {
            await _dealService.ChangeProbabilityAsync(id, Probability);
            await LogAsync(deal, $"set the probability to {Probability}%");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            ProbabilityError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostEffortAsync(int id, int itemId)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (!IsDevelopment)
        {
            return Forbid();
        }

        try
        {
            await _dealService.SetScopeEffortAsync(id, itemId, EffortLevel);
            await LogAsync(deal, $"rated the effort of a requirement as {EffortLevel}");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            ScopeError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public Task<IActionResult> OnPostAddGoalAsync(int id)
    {
        return RunAsync(id, _ => _dealService.AddGoalAsync(id, NewGoal), error => GoalError = error, log: "added a goal");
    }

    public Task<IActionResult> OnPostRemoveGoalAsync(int id, int goalId)
    {
        return RunAsync(id, _ => _dealService.RemoveGoalAsync(id, goalId), error => GoalError = error, log: "removed a goal");
    }

    public Task<IActionResult> OnPostAddScopeAsync(int id)
    {
        return RunAsync(id, _ => _dealService.AddScopeItemAsync(id, NewScopeItem, NewScopeInScope, NewScopeClientWords, NewScopePriority),
            error => ScopeError = error, log: "added a requirement");
    }

    public Task<IActionResult> OnPostToggleScopeAsync(int id, int itemId, bool inScope)
    {
        return RunAsync(id, _ => _dealService.SetScopeItemInScopeAsync(id, itemId, inScope), error => ScopeError = error, log: "changed whether a requirement is in scope");
    }

    public Task<IActionResult> OnPostRemoveScopeAsync(int id, int itemId)
    {
        return RunAsync(id, _ => _dealService.RemoveScopeItemAsync(id, itemId), error => ScopeError = error, log: "removed a requirement");
    }

    public async Task<IActionResult> OnPostCommentAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        try
        {
            await _commentService.AddAsync(id, User.GetEmployeeId(), CommentMessage);
            await LogAsync(deal, "posted a comment");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            CommentError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostLinkAsync(int id)
    {
        if (_dealService.GetById(id) == null)
        {
            return NotFound();
        }

        if (!IsDevelopment)
        {
            return Forbid();
        }

        if (ModuleId > 0)
        {
            await _dealService.LinkModuleAsync(id, ModuleId);
            await LogAsync(_dealService.GetById(id)!, "linked a module to the deal");
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUpdateModuleAsync(int id, int moduleId)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        try
        {
            if (ModelState.GetFieldValidationState(nameof(ModuleWeeks)) == ModelValidationState.Invalid)
            {
                throw new ArgumentException("Enter the production time in whole weeks, for example 3.");
            }

            if (ModelState.GetFieldValidationState(nameof(ModulePriceInEuros)) == ModelValidationState.Invalid)
            {
                throw new ArgumentException("Enter the deal price in whole euros, for example 12500.");
            }

            DealModule? current = _dealService.GetModules(id).FirstOrDefault(module => module.Id == moduleId);

            if (current == null)
            {
                throw new ArgumentException("This module is not linked to the deal.");
            }

            int? price = IsSales ? ModulePriceInEuros : current.DealPriceInCents / 100;
            int? weeks = IsDevelopment ? ModuleWeeks : current.DealProductionTimeInWeeks;

            await _dealService.UpdateDealModuleAsync(id, moduleId, price, weeks);
            await LogAsync(deal, "updated the price or production time of a module");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            ModuleError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCreateModuleAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (!IsDevelopment)
        {
            return Forbid();
        }

        try
        {
            string? bindingError = ModelState
                .Where(entry => entry.Key.StartsWith(nameof(NewModule) + ".") && entry.Value is { ValidationState: ModelValidationState.Invalid })
                .SelectMany(entry => entry.Value!.Errors)
                .Select(error => string.IsNullOrEmpty(error.ErrorMessage) ? "Check the module fields: the weeks must be a whole number." : error.ErrorMessage)
                .FirstOrDefault();

            if (bindingError != null)
            {
                throw new ArgumentException(bindingError);
            }

            await _dealService.CreateModuleForDealAsync(id, NewModule);
            await LogAsync(deal, "created a new module and linked it to the deal");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            NewModuleError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUnlinkAsync(int id, int moduleId)
    {
        if (!IsDevelopment)
        {
            return Forbid();
        }

        await _dealService.UnlinkModuleAsync(id, moduleId);
        await LogAsync(_dealService.GetById(id)!, "unlinked a module from the deal");

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostLinkContactAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (ContactId > 0)
        {
            await _dealService.LinkContactAsync(deal, ContactId);
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCreateContactAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(NewContact.FirstName) || string.IsNullOrWhiteSpace(NewContact.LastName) ||
            string.IsNullOrWhiteSpace(NewContact.Email) || string.IsNullOrWhiteSpace(NewContact.PhoneNumber))
        {
            Deal = deal;
            NewContactError = "Fill in first name, last name, email address and phone number.";
            LoadPage(id);
            return Page();
        }

        NewContact.CompanyName = deal.ClientCompanyName;
        await _dealService.CreateContactAsync(id, NewContact);

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUnlinkContactAsync(int id, int clientId)
    {
        await _dealService.UnlinkContactAsync(id, clientId);

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAddTeamMemberAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        try
        {
            await _dealService.AddTeamMemberAsync(deal, TeamMemberId);
            await LogAsync(deal, "added a person to the team");
        }
        catch (ArgumentException exception)
        {
            Deal = deal;
            TeamError = exception.Message;
            LoadPage(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveTeamMemberAsync(int id, int employeeId)
    {
        await _dealService.RemoveTeamMemberAsync(id, employeeId);

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemovePrimaryAsync(int id)
    {
        Deal? deal = _dealService.GetById(id);

        if (deal == null)
        {
            return NotFound();
        }

        await _dealService.RemovePrimaryContactAsync(deal);

        return RedirectToPage(new { id });
    }

    private void LoadPage(int id)
    {
        History = _activityService.GetHistory(id);

        if (StatusId == 0)
        {
            StatusId = Deal.StatusId;
        }

        if (EditTitle == null)
        {
            EditTitle = Deal.Title;
            EditUseCases = Deal.UseCases;
            EditEstimatedDate = Deal.EstimatedDate;
            EditOwnerId = Deal.EmployeeId;
        }

        Statuses = _dealService.GetStatuses()
            .Select(status => new SelectListItem(status.Name, status.Id.ToString(), status.Id == Deal.StatusId))
            .ToList();
        WaitingOnOptions = new List<SelectListItem> { new("Nobody, the deal is not blocked", string.Empty, Deal.WaitingOn == null) };
        WaitingOnOptions.AddRange(DealService.WaitingOnParties
            .Select(party => new SelectListItem($"Waiting for {party}", party, party == Deal.WaitingOn)));
        Owners = _employeeService.GetSalesEmployees()
            .Select(employee => new SelectListItem(employee.FullName, employee.Id.ToString(), employee.Id == Deal.EmployeeId))
            .ToList();
        Goals = _dealService.GetGoals(id);
        ScopeItems = _dealService.GetScopeItems(id);
        LoadModules(id);
        LoadContacts(id);
        LoadTeam(id);
        LoadComments(id);
    }

    private void LoadContacts(int id)
    {
        Contacts = _dealService.GetContacts(id);
        AvailableContacts = _dealService.GetAvailableContacts(Deal)
            .Select(client => new SelectListItem($"{client.CompanyName} - {client.FirstName} {client.LastName}", client.Id.ToString()))
            .ToList();
    }

    private void LoadTeam(int id)
    {
        TeamMembers = _dealService.GetTeamMembers(id);
        AvailableTeamMembers = _dealService.GetAvailableTeamMembers(Deal)
            .Select(employee => new SelectListItem($"{employee.FullName} ({employee.RoleName})", employee.Id.ToString()))
            .ToList();
    }

    private void LoadComments(int id)
    {
        Comments = _commentService.GetForDeal(id);
    }

    private void LoadModules(int id)
    {
        LinkedModules = _dealService.GetModules(id);
        ProductionTimeInWeeks = _dealService.GetProductionTimeInWeeks(LinkedModules);
        TotalPriceInCents = _dealService.GetTotalPriceInCents(LinkedModules);
        EarliestDeliveryDate = _dealService.GetEarliestDeliveryDate(LinkedModules, DateTime.Today);
        EstimatedDateTooEarly = LinkedModules.Count > 0 && Deal.EstimatedDate.Date < EarliestDeliveryDate;

        HashSet<int> linkedIds = LinkedModules.Select(module => module.Id).ToHashSet();
        AllModules = _moduleService.GetAll()
            .OrderBy(module => module.Name)
            .Select(module => new SelectListItem(module.Name, module.Id.ToString()))
            .ToList();
        AvailableModules = _moduleService.GetAll()
            .Where(module => !linkedIds.Contains(module.Id))
            .OrderBy(module => module.Name)
            .Select(module => new SelectListItem($"{module.Name} ({module.ProductionTimeInWeeks} {(module.ProductionTimeInWeeks == 1 ? "week" : "weeks")})", module.Id.ToString()))
            .ToList();
    }
}