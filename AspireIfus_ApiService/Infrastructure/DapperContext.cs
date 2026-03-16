using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using AspireIfus_ApiService.Models;

namespace AspireIfus_ApiService.Infrastructure
{
    public class DapperContext(IConfiguration configuration)
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection");

        public async Task<IEnumerable<ProjectDetails?>> GetProjectsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<ProjectDetails?>("GetProjectsById", commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<ProjectFunding>> GetProjectAllocationAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new { ProjectId = id };
            return await connection.QueryAsync<ProjectFunding>("GetProjectFundingById", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<Investor>> GetInvestorsAsync()
        {
            using var connection = new SqlConnection(_connectionString);
            return await connection.QueryAsync<Investor>("GetAllInvestors", commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<ProjectDetails>> GetProjectByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new { ProjectId = id };
            return await connection.QueryAsync<ProjectDetails>("GetProjectsById", parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<ProjectDetails>> SearchProjects(string query)
        {
            using var connection = new SqlConnection(_connectionString);
            var parameters = new { SearchValue = query };
            return await connection.QueryAsync<ProjectDetails>("GetProjectsSearchAllColumns", parameters, commandType: CommandType.StoredProcedure);
        }

    }
}
