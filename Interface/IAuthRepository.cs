public interface IAuthRepository
{
    Task<User?> Login(string username, string password);
}
