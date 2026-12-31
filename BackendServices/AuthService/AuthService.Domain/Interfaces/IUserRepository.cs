using AuthService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthService.Domain.Interfaces
{
    public interface IUserRepository
    {
        bool RegisterUser(User user, string Role);

        User GetUserByEmail(string email);
    }
}
