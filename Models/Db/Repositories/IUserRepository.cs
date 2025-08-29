using Auth.Models.Entityes;

namespace Auth.Models.Db.Repositories
{
    public interface IUserRepository
    {
        User GetByLogin(string username);

        void AddUser(User user);
    }
}
