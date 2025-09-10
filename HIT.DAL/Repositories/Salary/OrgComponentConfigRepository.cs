using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models.Salary;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Salary
{
    public class OrgComponentConfigRepository : IOrgComponentConfigRepository
    {
        private readonly string _connectionString;

        public OrgComponentConfigRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<OrgComponentConfig>> GetComponentConfigsByOrgAsync(int orgId)
        {
            var list = new List<OrgComponentConfig>();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_GetOrgComponentConfig", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@OrgId", orgId);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new OrgComponentConfig
                {
                    ComponentConfigId = Convert.ToInt32(reader["ComponentConfigId"]),
                    OrgId = Convert.ToInt32(reader["OrgId"]),
                    ComponentName = Convert.ToString(reader["ComponentName"]),
                    IsEnabled = Convert.ToBoolean(reader["IsEnabled"]),
                    CalculationType = Convert.ToInt32(reader["CalculationType"]),
                    PercentageValue = reader["PercentageValue"] != DBNull.Value ? Convert.ToDecimal(reader["PercentageValue"]) : null,
                    FixedAmount = reader["FixedAmount"] != DBNull.Value ? Convert.ToDecimal(reader["FixedAmount"]) : null
                });
            }

            return list;
        }

        public async Task<bool> BulkUpsertComponentConfigsAsync(List<OrgComponentConfig> components)
        {
            var dt = new DataTable();
            dt.Columns.Add("ComponentConfigId", typeof(int));
            dt.Columns.Add("OrgId", typeof(int));
            dt.Columns.Add("ComponentName", typeof(string));
            dt.Columns.Add("IsEnabled", typeof(bool));
            dt.Columns.Add("CalculationType", typeof(int));
            dt.Columns.Add("PercentageValue", typeof(decimal));
            dt.Columns.Add("FixedAmount", typeof(decimal));

            foreach (var item in components)
            {
                dt.Rows.Add(item.ComponentConfigId, item.OrgId, item.ComponentName, item.IsEnabled, item.CalculationType,
                    (object?)item.PercentageValue ?? DBNull.Value,
                    (object?)item.FixedAmount ?? DBNull.Value);
            }

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_UpsertOrgComponentConfigs", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            var tvp = new SqlParameter("@ComponentConfigTable", SqlDbType.Structured)
            {
                TypeName = "dbo.ComponentConfigType", // You’ll define this below ⬇️
                Value = dt
            };

            cmd.Parameters.Add(tvp);
            await conn.OpenAsync();
            var rows = await cmd.ExecuteNonQueryAsync();

            return rows > 0;
        }

        public async Task<OrgComponentConfig?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_GetComponentById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ComponentConfigId", id);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            if (reader.Read())
            {
                return new OrgComponentConfig
                {
                    ComponentConfigId = Convert.ToInt32(reader["ComponentConfigId"]),
                    OrgId = Convert.ToInt32(reader["OrgId"]),
                    ComponentName = Convert.ToString(reader["ComponentName"]) ?? "",
                    IsEnabled = Convert.ToBoolean(reader["IsEnabled"]),
                    CalculationType = Convert.ToInt32(reader["CalculationType"]),
                    PercentageValue = reader["PercentageValue"] as decimal?,
                    FixedAmount = reader["FixedAmount"] as decimal?
                };
            }

            return null;
        }

        public async Task<OrgComponentConfig?> UpdateByIdAsync(int id, OrgComponentConfig dto)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_UpdateComponentById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ComponentConfigId", id);
            cmd.Parameters.AddWithValue("@OrgId", dto.OrgId);
            cmd.Parameters.AddWithValue("@ComponentName", dto.ComponentName);
            cmd.Parameters.AddWithValue("@IsEnabled", dto.IsEnabled);
            cmd.Parameters.AddWithValue("@CalculationType", dto.CalculationType);
            cmd.Parameters.AddWithValue("@PercentageValue", (object?)dto.PercentageValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FixedAmount", (object?)dto.FixedAmount ?? DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

            return await GetByIdAsync(id); // Return updated result
        }


        public async Task<bool> DeleteByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("usp_DeleteComponentById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@ComponentConfigId", id);
            await conn.OpenAsync();

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
    }
}
