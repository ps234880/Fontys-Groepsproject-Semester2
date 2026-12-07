using Dashboard_Sales_Dev.Logic.Interfaces;
using Dashboard_Sales_Dev.Logic.Models;

namespace Dashboard_Sales_Dev.Logic.Services;

public class ActivityService
{
    public const int HistoryCount = 50;
    public const int NotificationCount = 100;

    private readonly IActivityRepository _activityRepository;
    private readonly IDealRepository _dealRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public ActivityService(IActivityRepository activityRepository, IDealRepository dealRepository, IEmployeeRepository employeeRepository)
    {
        _activityRepository = activityRepository;
        _dealRepository = dealRepository;
        _employeeRepository = employeeRepository;
    }

    public List<DealHistoryEntry> GetHistory(int dealId)
    {
        return _activityRepository.GetHistory(dealId, HistoryCount);
    }

    public async Task RecordAsync(Deal deal, Employee actor, string message, bool notifyAllDevelopment = false)
    {
        string text = (message ?? string.Empty).Trim();

        if (text.Length == 0)
        {
            return;
        }

        if (text.Length > 480)
        {
            text = text[..480];
        }

        await _activityRepository.AddHistoryAsync(deal.Id, actor.Id, text);

        HashSet<int> recipients = new HashSet<int> { deal.EmployeeId };

        foreach (Employee member in _dealRepository.GetTeamMembers(deal.Id))
        {
            recipients.Add(member.Id);
        }

        if (notifyAllDevelopment)
        {
            foreach (Employee developer in _employeeRepository.GetByRole(EmployeeService.DevelopmentRole))
            {
                recipients.Add(developer.Id);
            }
        }

        recipients.Remove(actor.Id);

        if (recipients.Count > 0)
        {
            string name = string.IsNullOrWhiteSpace(actor.FullName) ? "Someone" : actor.FullName;
            await _activityRepository.AddNotificationsAsync(recipients, deal.Id, $"{name} {text}");
        }
    }

    public List<Notification> GetNotifications(int employeeId)
    {
        return _activityRepository.GetNotifications(employeeId, NotificationCount);
    }

    public int CountUnread(int employeeId)
    {
        return _activityRepository.CountUnread(employeeId);
    }

    public Task MarkAllReadAsync(int employeeId)
    {
        return _activityRepository.MarkAllReadAsync(employeeId);
    }
}
