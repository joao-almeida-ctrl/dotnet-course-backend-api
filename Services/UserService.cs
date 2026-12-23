using MinimalApi.Models;

public sealed class UserService : IUserService
{
    private readonly Dictionary<Guid, User> _users = [];
    private readonly Lock _lock = new();

    public IReadOnlyCollection<User> GetAll()
    {
        lock (_lock)
        {
            return _users.Values.ToArray();
        }
    }

    public User? GetById(Guid userId)
    {
        lock (_lock)
        {
            return _users.GetValueOrDefault(userId);
        }
    }

    public bool TryCreate(User user)
    {
        lock (_lock)
        {
            return _users.TryAdd(user.UserId, user);
        }
    }

    public bool TryUpdate(Guid userId, User user)
    {
        lock (_lock)
        {
            if (!_users.ContainsKey(userId))
            {
                return false;
            }

            _users[userId] = user;
            return true;
        }
    }

    public bool TryDelete(Guid userId)
    {
        lock (_lock)
        {
            return _users.Remove(userId);
        }
    }
}
