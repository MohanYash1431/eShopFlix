using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using BC = BCrypt.Net.BCrypt;

namespace AuthService.Application.Services
{
    public class UserAppService : IUserAppService
    {
        private readonly IUserRepository _userRepository; 
        private readonly IMapper _mapper; 
        private readonly IConfiguration _configuration;

        public UserAppService(IUserRepository userRepository, IMapper mapper, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
        }

        private string GenerateJWT(UserDTO user)
        {
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key is missing.");
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            int ExpireMinutes = Convert.ToInt32(_configuration["Jwt:ExpireMinutes"]);

            var roles = user.Roles ?? System.Array.Empty<string>();

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Name ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim("Roles", string.Join(",", roles)),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"], 
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(ExpireMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public UserDTO LoginUser(LoginDTO loginDTO)
        {
            User user = _userRepository.GetUserByEmail(loginDTO.Email);

            if(user != null)
            {
                bool isPasswordValid = BC.Verify(loginDTO.Password, user.Password);
                if (isPasswordValid)
                {
                    UserDTO model = _mapper.Map<UserDTO>(user);
                    model.Token = GenerateJWT(model);
                    return model;
                }
            }
            return null;
        }

        public bool SignUpUser(SignUpDTO signUpDTO, string Role)
        {
            User existingUser = _userRepository.GetUserByEmail(signUpDTO.Email);
            if (existingUser != null)
            {
                return false;
            }

            // Hash the password before storing it
            string hashedPassword = BC.HashPassword(signUpDTO.Password);
            signUpDTO.Password = hashedPassword;
            User newUser = _mapper.Map<User>(signUpDTO);
            bool isCreated = _userRepository.RegisterUser(newUser, Role);
            return isCreated;
        }
    }
}
