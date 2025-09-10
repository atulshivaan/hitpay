using DocumentFormat.OpenXml.Spreadsheet;
using HIT.DAL.Interfaces.Policy;
using HIT.DAL.Models.Policy;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Policy
{
    public class HolidayListRepository : IHolidayListRepository
    {
        private readonly string _connectionString;

        public HolidayListRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> AddHolidayAsync(HolidayListMaster model)
        {
            model.HolidayId = 0; // Assuming 0 means "new"
            return await InsertOrUpdateHolidayAsync(model);
        }

        public async Task<bool> UpdateHolidayAsync(HolidayListMaster model)
        {
            var result = await InsertOrUpdateHolidayAsync(model);
            return result > 0;
        }

        private async Task<int> InsertOrUpdateHolidayAsync(HolidayListMaster model)
        {
            try
            {
                using SqlConnection connection = new(_connectionString);
                using SqlCommand command = new("usp_InsertOrUpdateHoliday", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@HolidayId", model.HolidayId);
                command.Parameters.AddWithValue("@HolidayName", model.HolidayName);
                command.Parameters.AddWithValue("@HolidayDate", model.HolidayDate);
                command.Parameters.AddWithValue("@HolidayType", model.HolidayType);
                command.Parameters.AddWithValue("@description", model.Description ?? string.Empty);
                command.Parameters.AddWithValue("@IsOptional", model.IsOptional);
                command.Parameters.AddWithValue("@IsRecurring", model.IsRecurring);
                command.Parameters.AddWithValue("@isActive", model.IsActive);
                command.Parameters.AddWithValue("@IsRestricted", model.IsRestricted);
                command.Parameters.AddWithValue("@WorkLocationId", model.WorkLocationId);
                command.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);
                command.Parameters.AddWithValue("@UpdatedBy", model.UpdatedBy);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[InsertOrUpdateHolidayAsync] Error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<HolidayListMaster>> GetAllHolidaysAsync()
        {
            var holidays = new List<HolidayListMaster>();

            try
            {
                using SqlConnection connection = new(_connectionString);
                using SqlCommand command = new("usp_GetAllHolidays", connection);
                command.CommandType = CommandType.StoredProcedure;

                await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    holidays.Add(new HolidayListMaster
                    {
                        HolidayId = Convert.ToInt32(reader["HolidayId"]),
                        HolidayName = reader["HolidayName"].ToString(),
                        HolidayDate = Convert.ToDateTime(reader["HolidayDate"]),
                        HolidayType = reader["HolidayType"].ToString(),
                        IsRestricted = Convert.ToBoolean(reader["IsRestricted"]),
                        IsOptional = reader["IsOptional"] != DBNull.Value ? Convert.ToBoolean(reader["IsOptional"]) : false, // or whatever default
                        IsRecurring = Convert.ToBoolean(reader["IsRecurring"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        WorkLocationId = Convert.ToInt32(reader["WorkLocationId"]),
                        Description = reader["Description"]?.ToString(),

                        CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : 0,
                        UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? Convert.ToInt32(reader["UpdatedBy"]) : null,
                        CreatedOn = reader["CreatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedOn"]) : DateTime.MinValue,
                        UpdatedOn = reader["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["UpdatedOn"]) : (DateTime?)null
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetAllHolidaysAsync] Error: {ex.Message}");
                throw;
            }

            return holidays;
        }

        public async Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId)
        {
            HolidayListMaster? holiday = null;

            try
            {
                using SqlConnection connection = new(_connectionString);
                using SqlCommand command = new("usp_GetHolidayById", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@HolidayId", holidayId);

                await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    holiday = new HolidayListMaster
                    {
                        HolidayId = Convert.ToInt32(reader["HolidayId"]),
                        HolidayName = reader["HolidayName"].ToString(),
                        HolidayDate = Convert.ToDateTime(reader["HolidayDate"]),
                        HolidayType = reader["HolidayType"].ToString(),
                        IsRestricted = Convert.ToBoolean(reader["IsRestricted"]),
                        IsOptional = reader["IsOptional"] != DBNull.Value ? Convert.ToBoolean(reader["IsOptional"]) : false,
                        IsRecurring = Convert.ToBoolean(reader["IsRecurring"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        WorkLocationId = Convert.ToInt32(reader["WorkLocationId"]),
                        Description = reader["Description"]?.ToString(),
                        CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : 0,
                        UpdatedBy = reader["UpdatedBy"] != DBNull.Value ? Convert.ToInt32(reader["UpdatedBy"]) : null,
                        CreatedOn = reader["CreatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedOn"]) : DateTime.MinValue,
                        UpdatedOn = reader["UpdatedOn"] != DBNull.Value ? Convert.ToDateTime(reader["UpdatedOn"]) : (DateTime?)null
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetHolidayByIdAsync] Error: {ex.Message}");
                throw;
            }

            return holiday;
        }


        public async Task<bool> DeleteHolidayAsync(int holidayId)
        {
            try
            {
                using SqlConnection connection = new(_connectionString);
                using SqlCommand command = new("usp_DeleteHoliday", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@HolidayId", holidayId);

                await connection.OpenAsync();
                int rowsAffected = await command.ExecuteNonQueryAsync();

                Console.WriteLine($"[DeleteHolidayAsync] rowsAffected: {rowsAffected}");

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DeleteHolidayAsync] Error: {ex.Message}");
                throw;
            }
        }
    }

}
