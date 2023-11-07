using MuTian.Sky.Core.Dependency;
using MuTian.Sky.JWT.Models;

namespace MuTian.Sky.JWT.Interfaces
{
    public interface IJwtManager
    {
        string CreateToken<T>(ModelClaimValue<T> claimValue);
    }
}
