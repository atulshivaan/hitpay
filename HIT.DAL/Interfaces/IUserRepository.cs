using HIT.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailOrPhoneAsync(string contact);
        Task<User> CreateUserAsync(User user);
        Task UpdateVerificationAsync(string contact);
        Task UpdatePasswordAsync(string emailOrPhone, string newPasswordHash);
        Task SaveRefreshTokenAsync(RefreshToken token);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task<List<RefreshToken>> GetAllActiveRefreshTokensAsync();
        Task RevokeRefreshTokenAsync(RefreshToken token);

        Task SaveTrialAsync(UserTrial trial);
        Task<UserTrial?> GetTrialByUserIdAsync(int userId);

        Task<User?> GetByIdAsync(int userId);
        Task UpdateUserAsync(User user);
        Task SavePasswordResetTokenAsync(PasswordResetToken token);
        Task<PasswordResetToken?> GetValidPasswordResetTokenAsync(string resetToken);
        Task<bool> MarkPasswordResetTokenAsUsedAsync(int tokenId); // ✅ Updated signature
    }
}
