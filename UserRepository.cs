using UserManagementAPI.Models;
namespace UserManagementAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly List<User> _users = new();
        public int _nextId = 1;
        public IEnumerable<User> GetAll() => _users;
        public User? GetById(int id) => _users.FirstOrDefault(u =>u.Id == id);
        public User Add (User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
            return user;
        }
        public User? Update (int id, User updatedUser)
        {
            var existing = GetById(id);
            if(existing==null) return null;
            existing.FullName = updatedUser.FullName;
            existing.Email=updatedUser.Email;
            existing.Department = updatedUser.Department;
            return existing;
        }
        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            _users.Remove(user);
            return true;
        }
    }
}