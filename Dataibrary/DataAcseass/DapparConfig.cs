using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Dataibrary.DataAcseass
{
    public class DapparConfig : IConfig
    {
        public async Task<List<T>> LoadData<T, U>(string storedP, U par, string connStr)
        {
            if (string.IsNullOrEmpty(storedP))
            {
                throw new ArgumentException("Stored procedure name cannot be null or empty.", nameof(storedP));
            }
            try
            {
                using (var connection = new SqlConnection(connStr))
                {
                    var output = await connection.QueryAsync<T>(storedP, par, commandType: CommandType.StoredProcedure);
                    return output.AsList();
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed
                throw new Exception("An error occurred while loading data.", ex);
            }
        }

        public async Task SaveData<T>(string storedP, T par, string connStr)
        {
            try
            {
                using (var connection = new SqlConnection(connStr))
                {
                    await connection.ExecuteAsync(storedP, par, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions as needed
                throw new Exception("An error occurred while saving data.", ex);
            }
        }
    }
}
