namespace Application.Interface
{
    public interface ICurrentUser
    {
        string UserId { get; }
        bool IsAdmin { get; }
    }
}
