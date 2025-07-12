using HIT.DAL.db;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        private readonly AppDbContext _context; // 🔄 Updated

        public UserRepository(IConfiguration config, AppDbContext context) // 🔄 Updated
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
            _context = context;
        }

        public async Task<User?> GetByEmailOrPhoneAsync(string emailOrPhone)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_GetUserByEmailOrPhone", conn)
                {
                    CommandTimeout = 30,
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = emailOrPhone;

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        EmailOrPhone = reader.GetString(reader.GetOrdinal("EmailOrPhone")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Role = reader.GetString(reader.GetOrdinal("Role")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                    };
                }
                return null;
            }
            catch (SqlException ex)
            {
                // Log and rethrow or handle gracefully
                Console.WriteLine($"SQL Error: {ex.Message}");
                throw; // Or return null if you want to suppress it
            }
            catch (Exception ex)
            {
                // Handle non-SQL errors
                Console.WriteLine($"General Error: {ex.Message}");
                throw;
            }
        }

        public async Task<User> CreateUserAsync(User user)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_CreateUser", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = user.EmailOrPhone;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = user.PasswordHash;
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;
                cmd.Parameters.Add("@IsVerified", SqlDbType.Bit).Value = user.IsVerified;
                cmd.Parameters.Add("@CreatedAt", SqlDbType.DateTime).Value = user.CreatedAt;

                var userIdParam = new SqlParameter("@UserId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(userIdParam);

                await cmd.ExecuteNonQueryAsync();
                user.UserId = (int)userIdParam.Value;

                return user;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Error: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateVerificationAsync(string emailOrPhone)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_UpdateVerificationStatus", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = emailOrPhone;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Error: {ex.Message}");
                throw;
            }
        }

        public async Task UpdatePasswordAsync(string contact, string hashedPassword)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_UpdateUserPassword", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 100).Value = contact;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = hashedPassword;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while updating password: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while updating password: {ex.Message}");
                throw;
            }
        }

        public async Task SaveRefreshTokenAsync(RefreshToken token)
        {
            try
            {
                await _context.RefreshTokens.AddAsync(token);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                // Use a logger in real projects (ILogger), not Console.
                Console.WriteLine($"Database error while saving refresh token: {dbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving refresh token: {ex.Message}");
                throw;
            }
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            try
            {
                return await _context.RefreshTokens
                    .Include(rt => rt.User) // Eager-load User info (assuming needed downstream)
                    .FirstOrDefaultAsync(rt => rt.Token == token && !rt.IsRevoked);
            }
            catch (Exception ex)
            {
                // Replace with ILogger in production
                Console.WriteLine($"Error fetching refresh token: {ex.Message}");
                throw;
            }
        }

        public async Task<List<RefreshToken>> GetAllActiveRefreshTokensAsync()
        {
            try
            {
                return await _context.RefreshTokens
                    .Include(rt => rt.User)
                    .Where(rt => !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Log the error (ILogger recommended in real projects)
                Console.WriteLine($"Error fetching active refresh tokens: {ex.Message}");
                throw; // or return new List<RefreshToken>() if you prefer to swallow the error
            }
        }

        public async Task RevokeRefreshTokenAsync(RefreshToken token)
        {
            try
            {
                token.IsRevoked = true;
                _context.RefreshTokens.Update(token);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error during token revoke: {dbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during token revoke: {ex.Message}");
                throw;
            }
        }

        public async Task SaveTrialAsync(UserTrial trial)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_SaveUserTrial", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = trial.UserId;
                cmd.Parameters.Add("@TrialStart", SqlDbType.DateTime).Value = trial.TrialStart;
                cmd.Parameters.Add("@TrialEnd", SqlDbType.DateTime).Value = trial.TrialEnd;

                await cmd.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while saving trial: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving trial: {ex.Message}");
                throw;
            }
        }


        public async Task<UserTrial?> GetTrialByUserIdAsync(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_GetUserTrialByUserId", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new UserTrial
                    {
                        TrialId = reader.GetInt32(reader.GetOrdinal("TrialId")),
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        TrialStart = reader.GetDateTime(reader.GetOrdinal("TrialStart")),
                        TrialEnd = reader.GetDateTime(reader.GetOrdinal("TrialEnd")),
                    };
                }

                return null;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL error while fetching trial: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching trial: {ex.Message}");
                throw;
            }
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_GetUserById", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new User
                    {
                        UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        EmailOrPhone = reader.GetString(reader.GetOrdinal("EmailOrPhone")),
                        PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Role = reader.GetString(reader.GetOrdinal("Role")),
                        IsVerified = reader.GetBoolean(reader.GetOrdinal("IsVerified")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("ImageUrl"))
                    };
                }

                return null;
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error while fetching user by ID: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while fetching user by ID: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();

                using var cmd = new SqlCommand("usp_UpdateUser", conn)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 30
                };

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = user.Name;
                cmd.Parameters.Add("@EmailOrPhone", SqlDbType.NVarChar, 100).Value = user.EmailOrPhone;
                cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 200).Value = user.PasswordHash ?? (object)DBNull.Value;
                cmd.Parameters.Add("@Role", SqlDbType.NVarChar, 50).Value = user.Role;
                cmd.Parameters.Add("@IsVerified", SqlDbType.Bit).Value = user.IsVerified;

                int rows = await cmd.ExecuteNonQueryAsync();
                Console.WriteLine($"Updated rows: {rows}");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error during user update: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error during user update: {ex.Message}");
                throw;
            }
        }
        public async Task SavePasswordResetTokenAsync(PasswordResetToken token)
        {
            try
            {
                await _context.PasswordResetTokens.AddAsync(token);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error while saving reset token: {dbEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while saving reset token: {ex.Message}");
                throw;
            }
        }

        public async Task<PasswordResetToken?> GetValidPasswordResetTokenAsync(string token)
        {
            try
            {
                return await _context.PasswordResetTokens
                    .Include(t => t.User)
                    .FirstOrDefaultAsync(t =>
                        t.Token == token &&
                        !t.IsUsed &&
                        t.ExpiresAt > DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving valid password reset token: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> MarkPasswordResetTokenAsUsedAsync(int tokenId)
        {
            try
            {
                var token = await _context.PasswordResetTokens.FindAsync(tokenId);
                if (token == null)
                {
                    Console.WriteLine($"Password reset token with ID {tokenId} not found.");
                    return false;
                }

                token.IsUsed = true;

                // No need to call Update(token); EF tracks changes
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"Database error while marking token as used: {dbEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error while marking token as used: {ex.Message}");
                return false;
            }
        }
    }
}
