using System.ComponentModel.DataAnnotations;
using Dashboard_Sales_Dev.Logic.Models;
using Dashboard_Sales_Dev.Logic.Services;
using Dashboard_Sales_Dev.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Customer = Dashboard_Sales_Dev.Logic.Models.Client;

namespace Dashboard_Sales_Dev.Pages.Deals;

public class NewModel : PageModel
{
    private readonly DealService _dealService;
    private readonly EmployeeService _employeeService;
    private readonly ActivityService _activityService;

    public NewModel(DealService dealService, EmployeeService employeeService, ActivityService activityService)
    {
        _activityService = activityService;
        _dealService = dealService;
        _employeeService = employeeService;
    }

    [BindProperty]
    public DealInput Input { get; set; } = new();

    public List<SelectListItem> Owners { get; private set; } = new();
    public List<SelectListItem> Clients { get; private set; } = new();

    private static readonly string[] NewClientFields =
    [
        nameof(DealInput.CompanyName), nameof(DealInput.FirstName), nameof(DealInput.LastName),
        nameof(DealInput.Email), nameof(DealInput.PhoneNumber)
    ];

    public void OnGet()
    {
        Input.EstimatedDate = DateTime.Today.AddMonths(3);
        Input.Probability = 10;
        Input.OwnerId = DefaultOwnerId();
        LoadLists();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.ExistingClientId > 0)
        {
            foreach (string field in NewClientFields)
            {
                ModelState.Remove($"{nameof(Input)}.{field}");
            }
        }

        if (Input.OwnerId <= 0)
        {
            Input.OwnerId = DefaultOwnerId();
            ModelState.Remove($"{nameof(Input)}.{nameof(DealInput.OwnerId)}");
        }

        if (!ModelState.IsValid)
        {
            LoadLists();
            return Page();
        }

        Customer client = new Customer
        {
            CompanyName = (Input.CompanyName ?? string.Empty).Trim(),
            FirstName = (Input.FirstName ?? string.Empty).Trim(),
            LastName = (Input.LastName ?? string.Empty).Trim(),
            Email = (Input.Email ?? string.Empty).Trim(),
            PhoneNumber = (Input.PhoneNumber ?? string.Empty).Trim()
        };

        Deal deal = new Deal
        {
            EmployeeId = Input.OwnerId,
            Title = (Input.Title ?? string.Empty).Trim(),
            UseCases = Input.UseCases,
            EstimatedDate = Input.EstimatedDate,
            Probability = Input.Probability
        };

        List<DealScopeItem> scopeItems = SplitLines(Input.InScope)
            .Select(line => new DealScopeItem { Description = line, InScope = true })
            .Concat(SplitLines(Input.OutOfScope).Select(line => new DealScopeItem { Description = line, InScope = false }))
            .ToList();

        int dealId;

        try
        {
            dealId = Input.ExistingClientId > 0
                ? await _dealService.CreateWithExistingClientAsync(Input.ExistingClientId, deal, SplitLines(Input.Goals), scopeItems)
                : await _dealService.CreateWithNewClientAsync(client, deal, SplitLines(Input.Goals), scopeItems);
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            LoadLists();
            return Page();
        }

        Deal? created = _dealService.GetById(dealId);
        Employee? actor = _employeeService.GetAll().FirstOrDefault(employee => employee.Id == User.GetEmployeeId());

        if (created != null && actor != null)
        {
            await _activityService.RecordAsync(created, actor, "created the deal " + created.Title, notifyAllDevelopment: true);
        }

        return RedirectToPage("/Deals/Detail", new { id = dealId });
    }

    private static List<string> SplitLines(string? text)
    {
        return (text ?? string.Empty)
            .Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
    }

    private int DefaultOwnerId()
    {
        return User.IsInRole(EmployeeService.SalesRole) ? User.GetEmployeeId() : 0;
    }

    private void LoadLists()
    {
        Owners = _employeeService.GetAll()
            .Where(employee => employee.RoleName == EmployeeService.SalesRole)
            .Select(employee => new SelectListItem(employee.FullName, employee.Id.ToString()))
            .ToList();
        Clients = _dealService.GetAllClients()
            .Select(client => new SelectListItem($"{client.CompanyName} - {client.FirstName} {client.LastName}", client.Id.ToString()))
            .ToList();
    }

    public class DealInput
    {
        public int ExistingClientId { get; set; }

        [Required(ErrorMessage = "Enter a company name.")]
        public string? CompanyName { get; set; }

        [Required(ErrorMessage = "Enter the first name of the contact person.")]
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string? Email { get; set; }

        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = "Enter a project name.")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "Add at least one goal for the project.")]
        public string? Goals { get; set; }

        public string? UseCases { get; set; }

        public string? InScope { get; set; }

        public string? OutOfScope { get; set; }

        [Required(ErrorMessage = "Choose an estimated date.")]
        public DateTime EstimatedDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choose an owner.")]
        public int OwnerId { get; set; }

        [Range(0, 100, ErrorMessage = "Enter a probability between 0 and 100 percent.")]
        public int Probability { get; set; }
    }
}