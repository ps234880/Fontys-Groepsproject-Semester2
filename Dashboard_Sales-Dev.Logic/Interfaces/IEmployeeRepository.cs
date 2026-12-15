using Dashboard_Sales_Dev.Logic.Models;

namespace Dashboard_Sales_Dev.Logic.Interfaces;

public interface IEmployeeRepository
{
    List<Employee> GetAll();
    List<Employee> GetByRole(string roleName);
    Employee? GetById(int id);
    (Employee Employee, string PasswordHash)? GetLoginByEmail(string email);
    string? GetTheme(int employeeId);
    Task UpdateThemeAsync(int employeeId, string? theme);
}
