using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthService.Application.Mappings
{
    public class AuthRegister : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<User, UserDTO>()
                .Map(dest => dest.UserId, src => src.Id)
                .Map(dest => dest.Roles, src => src.Roles.Select(r => r.Name).ToArray());

            config.NewConfig<SignUpDTO, User>()
                .Map(dest => dest.PhoneNumber, src => src.Phone)
                .Map(dest => dest.CreatedDate, src => DateTime.UtcNow);
        }
    }
}
