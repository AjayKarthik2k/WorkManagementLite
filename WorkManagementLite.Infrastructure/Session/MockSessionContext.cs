// WorkManagementLite.Infrastructure/Session/MockSessionContext.cs
namespace WorkManagementLite.Infrastructure.Session;

public class MockSessionContext : ISessionContext
{
    public string UserId => "user-123";
    public long TenantId => 1001;
    public string UserRole => "Admin";
    public bool IsAuthenticated => true;
}