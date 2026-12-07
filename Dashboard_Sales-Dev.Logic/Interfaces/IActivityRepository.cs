using Dashboard_Sales_Dev.Logic.Models;

namespace Dashboard_Sales_Dev.Logic.Interfaces;

public interface IActivityRepository
{
    Task AddHistoryAsync(int dealId, int? employeeId, string message);
    List<DealHistoryEntry> GetHistory(int dealId, int count);

    Task AddNotificationsAsync(IEnumerable<int> employeeIds, int dealId, string message);
    List<Notification> GetNotifications(int employeeId, int count);
    int CountUnread(int employeeId);
    Task MarkAllReadAsync(int employeeId);
}
