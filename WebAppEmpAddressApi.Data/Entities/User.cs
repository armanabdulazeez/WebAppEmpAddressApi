using System;
using System.Collections.Generic;
using WebAppEmpAddressApi.Domain.Models;

namespace WebAppEmpAddressApi.Data.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public virtual Employee? Employee { get; set; }

    public User FromModel(UserModel userModel)
    {
        if (userModel != null)
        {
            UserId = userModel.UserId;
            Username = userModel.Username;
            Password = userModel.Password;
            Role = userModel.Role;
        }
        return this;
    }

    public UserModel ToModel()
    {
        return new UserModel
        {
            UserId = UserId,
            Username = Username,
            Role = Role,
            Password = Password
        };
    }
}
