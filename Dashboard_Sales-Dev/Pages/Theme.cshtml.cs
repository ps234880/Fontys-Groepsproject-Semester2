using Dashboard_Sales_Dev.Authentication;
using Dashboard_Sales_Dev.Logic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Dashboard_Sales_Dev.Pages;

public class ThemeModel : PageModel
{
    private readonly EmployeeService _employeeService;

    public ThemeModel(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public IActionResult OnGet()
    {
        return NotFound();
    }

    public async Task<IActionResult> OnPostAsync(string? theme)
    {
        try
        {
            await _employeeService.SaveThemeAsync(User.GetEmployeeId(), theme);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }

        return new NoContentResult();
    }
}
