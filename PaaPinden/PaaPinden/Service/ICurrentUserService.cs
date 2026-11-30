namespace PaaPinden.Service
{
    public interface ICurrentUserService
    {
        
            Task<string?> GetUserIdAsync();
        
    }
}
