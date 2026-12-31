using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthService.Infrastructure.Persistence.Repositories
{
    internal class UserRepository : IUserRepository
    {
        private readonly AuthServiceContext _db;

        public UserRepository(AuthServiceContext db)
        {
            _db = db;
        }
        public User GetUserByEmail(string email)
        {
            return _db.Users.Include(u => u.Roles).Where(u => u.Email == email).FirstOrDefault();
        }

        public bool RegisterUser(User user, string Role)
        {
            Role existingRole = _db.Roles.Where(r => r.Name == Role).FirstOrDefault();
            if(existingRole == null)
            {
                return false;
            }
                
            user.Roles.Add(existingRole);
            _db.Users.Add(user);
            _db.SaveChanges();
            return true;
        }
    }
}
