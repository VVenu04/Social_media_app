using System;
using Friend.Entities;

namespace Friend.Interface;

public interface ITokenService
{
    string CreateToken(AppUser user);
}
