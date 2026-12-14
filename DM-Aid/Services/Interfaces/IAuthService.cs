

namespace DM_Aid.Services.Interfaces
{
    public interface IAuthService
    {
        Task SignUp(string email, string password, string adminName);
        Task LogIn(string email, string password);
        Task SignOut();
        Supabase.Gotrue.User? CurrentUser();
        string? CurrentUserId();

        Task<string?> CurrentUserIdAsync();
    }
}
