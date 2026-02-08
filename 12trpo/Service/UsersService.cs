using _12trpo.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace _12trpo.Service
{
    public class UsersService
    {

        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UsersService()
        {
            GetAll();
        }

        public void Add(User user)
        {
        
            var _user = new User
            {
                Name = user.Name,
                Email = user.Email,
                Login = user.Login.ToLower(),
                Password = user.Password,
                RoleId = user.RoleId,
                Role = user.Role,
                UserProfile = user.UserProfile,
            };
            _db.Add<User>(_user);
            Commit();
            Users.Add(_user);
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users.Include(u=>u.UserProfile).Include(u=>u.Role).ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Remove(User user)
        {
            _db.Remove<User>(user);
            if (Commit() > 0)
                if (Users.Contains(user))
                    Users.Remove(user);
        }
    }
}