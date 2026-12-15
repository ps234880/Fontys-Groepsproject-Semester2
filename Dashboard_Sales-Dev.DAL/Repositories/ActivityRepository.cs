using Dashboard_Sales_Dev.Logic.Interfaces;
using Dashboard_Sales_Dev.Logic.Models;
using MySqlConnector;

namespace Dashboard_Sales_Dev.DAL.Repositories;

public class ActivityRepository : RepositoryBase, IActivityRepository
{
    public ActivityRepository(string connectionString) : base(connectionString)
    {
    }

    public async Task AddHistoryAsync(int dealId, int? employeeId, string message)
    {
        using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = new MySqlCommand("INSERT INTO deal_history (deal_id, employee_id, message, createdAt) VALUES (@dealId, @employeeId, @message, @createdAt);", connection);
        command.Parameters.AddWithValue("@dealId", dealId);
        command.Parameters.AddWithValue("@employeeId", employeeId ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@message", message);
        command.Parameters.AddWithValue("@createdAt", DateTime.Now);

        await command.ExecuteNonQueryAsync();
    }

    public List<DealHistoryEntry> GetHistory(int dealId, int count)
    {
        List<DealHistoryEntry> entries = new List<DealHistoryEntry>();

        using MySqlConnection connection = CreateConnection();
        connection.Open();

        using MySqlCommand command = new MySqlCommand(@"SELECT h.id, h.deal_id, h.message, h.createdAt, CONCAT(e.firstName, ' ', e.lastName) AS employeeName
FROM deal_history h
LEFT JOIN employee e ON h.employee_id = e.id
WHERE h.deal_id = @dealId
ORDER BY h.createdAt DESC, h.id DESC
LIMIT @count;", connection);
        command.Parameters.AddWithValue("@dealId", dealId);
        command.Parameters.AddWithValue("@count", count);
        using MySqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            entries.Add(new DealHistoryEntry
            {
                Id = reader.GetInt32("id"),
                DealId = reader.GetInt32("deal_id"),
                EmployeeName = reader.IsDBNull(reader.GetOrdinal("employeeName")) ? "Someone" : reader.GetString("employeeName"),
                Message = reader.GetString("message"),
                CreatedAt = reader.GetDateTime("createdAt")
            });
        }

        return entries;
    }

    public async Task AddNotificationsAsync(IEnumerable<int> employeeIds, int dealId, string message)
    {
        using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync();

        foreach (int employeeId in employeeIds.Distinct())
        {
            using MySqlCommand command = new MySqlCommand("INSERT INTO notification (employee_id, deal_id, message, createdAt) VALUES (@employeeId, @dealId, @message, @createdAt);", connection);
            command.Parameters.AddWithValue("@employeeId", employeeId);
            command.Parameters.AddWithValue("@dealId", dealId);
            command.Parameters.AddWithValue("@message", message);
            command.Parameters.AddWithValue("@createdAt", DateTime.Now);

            await command.ExecuteNonQueryAsync();
        }
    }

    public List<Notification> GetNotifications(int employeeId, int count)
    {
        List<Notification> notifications = new List<Notification>();

        using MySqlConnection connection = CreateConnection();
        connection.Open();

        using MySqlCommand command = new MySqlCommand(@"SELECT n.id, n.deal_id, n.message, n.createdAt, n.readAt, d.title, c.companyName
FROM notification n
INNER JOIN deal d ON n.deal_id = d.id
INNER JOIN client c ON d.client_id = c.id
WHERE n.employee_id = @employeeId
ORDER BY n.createdAt DESC, n.id DESC
LIMIT @count;", connection);
        command.Parameters.AddWithValue("@employeeId", employeeId);
        command.Parameters.AddWithValue("@count", count);
        using MySqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            notifications.Add(new Notification
            {
                Id = reader.GetInt32("id"),
                DealId = reader.GetInt32("deal_id"),
                Message = reader.GetString("message"),
                DealTitle = reader.GetString("title"),
                CompanyName = reader.GetString("companyName"),
                CreatedAt = reader.GetDateTime("createdAt"),
                IsRead = !reader.IsDBNull(reader.GetOrdinal("readAt"))
            });
        }

        return notifications;
    }

    public int CountUnread(int employeeId)
    {
        using MySqlConnection connection = CreateConnection();
        connection.Open();

        using MySqlCommand command = new MySqlCommand("SELECT COUNT(*) FROM notification WHERE employee_id = @employeeId AND readAt IS NULL;", connection);
        command.Parameters.AddWithValue("@employeeId", employeeId);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public async Task MarkAllReadAsync(int employeeId)
    {
        using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync();

        using MySqlCommand command = new MySqlCommand("UPDATE notification SET readAt = @readAt WHERE employee_id = @employeeId AND readAt IS NULL;", connection);
        command.Parameters.AddWithValue("@readAt", DateTime.Now);
        command.Parameters.AddWithValue("@employeeId", employeeId);

        await command.ExecuteNonQueryAsync();
    }
}
