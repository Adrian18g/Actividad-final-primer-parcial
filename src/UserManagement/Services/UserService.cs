using System.Collections.Generic;
using System.Linq;
using UserManagement.Models;

namespace UserManagement.Services
{
    public class UserService
    {
        private readonly List<User> _repository;

        public UserService()
        {
            _repository = new List<User>();
        }

        public string CreateUser(int id, string name, string username, string password)
        {
            if (id <= 0)
                return "Invalid Id";

            if (_repository.Any(u => u.Username == username))
                return "Username already exists";

            var user = new User
            {
                Id = id,
                FullName = name,
                Username = username,
                Password = password,
                IsActive = true
            };

            _repository.Add(user);

            return "User created successfully";
        }

        public bool ValidateAccess(string username, string password)
        {
            var user = _repository.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password &&
                u.IsActive);

            return user != null;
        }

        public bool DisableUser(string username)
        {
            var user = _repository.FirstOrDefault(u =>
                u.Username == username);

            if (user == null)
                return false;

            user.IsActive = false;

            return true;
        }
    }
}
