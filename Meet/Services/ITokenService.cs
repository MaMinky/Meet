using Meet.Models;

namespace Meet.Services
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
