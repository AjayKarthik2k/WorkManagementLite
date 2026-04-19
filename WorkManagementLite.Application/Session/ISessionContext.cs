public interface ISessionContext
{
    public string UserId { get; }
    public long TenantId { get; }
    public string UserRole { get; }
    public bool IsAuthenticated { get; }
}