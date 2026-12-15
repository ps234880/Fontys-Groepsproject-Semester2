using Dashboard_Sales_Dev.Authentication;
using Dashboard_Sales_Dev.Logic.Models;
using Dashboard_Sales_Dev.Logic.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Dashboard_Sales_Dev.Pages;

public class NotificationsModel : PageModel
{
    private readonly ActivityService _activityService;

    public NotificationsModel(ActivityService activityService)
    {
        _activityService = activityService;
    }

    public List<Notification> Notifications { get; private set; } = new();

    public void OnGet()
    {
        Notifications = _activityService.GetNotifications(User.GetEmployeeId());
    }

    public async Task<IActionResult> OnPostMarkReadAsync()
    {
        await _activityService.MarkAllReadAsync(User.GetEmployeeId());
        return RedirectToPage();
    }
}
