using Dashboard_Sales_Dev.Logic.Interfaces;
using Dashboard_Sales_Dev.Logic.Models;
using Dashboard_Sales_Dev.Logic.Security;
using Dashboard_Sales_Dev.Logic.Services;
using NSubstitute;

namespace Dashboard_Sales_Dev.Tests;

public class EmployeeServiceTests
{
    private readonly IEmployeeRepository _employees = Substitute.For<IEmployeeRepository>();
    private readonly EmployeeService _service;

    public EmployeeServiceTests()
    {
        _service = new EmployeeService(_employees);
    }

    [Fact]
    public void Hash_IsSaltedAndVerifies()
    {
        string first = PasswordHasher.Hash("secret-pass");
        string second = PasswordHasher.Hash("secret-pass");

        Assert.NotEqual(first, second);
        Assert.True(PasswordHasher.Verify("secret-pass", first));
        Assert.False(PasswordHasher.Verify("other-pass", first));
    }

    [Fact]
    public void Authenticate_CorrectPassword_ReturnsTheEmployee()
    {
        Employee employee = new() { Id = 3, RoleName = "Sales" };
        _employees.GetLoginByEmail("milan@example.com").Returns((employee, PasswordHasher.Hash("pw-123")));

        Assert.Same(employee, _service.Authenticate(" milan@example.com ", "pw-123"));
    }

    [Fact]
    public void Authenticate_WrongPassword_ReturnsNull()
    {
        _employees.GetLoginByEmail("milan@example.com").Returns((new Employee(), PasswordHasher.Hash("pw-123")));

        Assert.Null(_service.Authenticate("milan@example.com", "nope"));
    }

    [Fact]
    public void Authenticate_UnknownEmail_ReturnsNull()
    {
        _employees.GetLoginByEmail("x@example.com").Returns(((Employee, string)?)null);

        Assert.Null(_service.Authenticate("x@example.com", "pw"));
    }

    [Theory]
    [InlineData(null, "pw")]
    [InlineData("", "pw")]
    [InlineData("milan@example.com", null)]
    [InlineData("milan@example.com", "")]
    public void Authenticate_MissingInput_ReturnsNull(string? email, string? password)
    {
        Assert.Null(_service.Authenticate(email, password));
    }

    [Fact]
    public async Task SaveTheme_UnknownTheme_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SaveThemeAsync(1, "purple"));
    }
}
