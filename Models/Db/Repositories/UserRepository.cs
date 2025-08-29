using Auth.Models.Db.Context;
using Auth.Models.Entityes;
using Namotion.Reflection;

namespace Auth.Models.Db.Repositories
{
    public class UserRepository : IUserRepository
    {
        private AuthContext _context;

        public UserRepository(AuthContext context)
        {
            _context = context;

            User user1 = new User()
            {
                Id = Guid.NewGuid(),
                Name = "Иван",
                LastName = "Иванов",
                Email = "ivan@gmail.com",
                Password = "11",
                Login = "ivanov225"
            };
            User user2 = new User()
            {
                Id = Guid.NewGuid(),
                Name = "Иван",
                LastName = "Иванов",
                Email = "ivan@gmail.com",
                Password = "11",
                Login = "ivanov"
            };

            User user3 = new User()
            {
                Id = Guid.NewGuid(),
                Name = "Иван",
                LastName = "Иванов",
                Email = "ivan@gmail.com",
                Password = "11",
                Login = "ivan"
            };

            //AddUser(user1);
            //AddUser(user3);
            //AddUser(user2);
        }

        public User GetByLogin(string login)
        {
            var user = _context.Users.FirstOrDefault(x => x.Login == login);

            if (user == null) throw new Exception();

            user.Role = _context.Roles.FirstOrDefault(x => x.Id == user.RoleId);

            return user;
        }

        public void AddUser(User user)
        {
            var check = _context.Users.FirstOrDefault(x => x.Login == user.Login);

            if(check != null)
            {
                throw new Exception();
            }

            user.RoleId = 2;
            _context.Users.Add(user);
            _context.SaveChanges();
        }
    }
}
