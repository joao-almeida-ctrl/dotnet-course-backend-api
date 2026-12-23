using MinimalApi.Models;

public interface IUserService
{
    IReadOnlyCollection<User> GetAll();

    User? GetById(Guid userId);

    bool TryCreate(User user);

    bool TryUpdate(Guid userId, User user);

    bool TryDelete(Guid userId);
}
