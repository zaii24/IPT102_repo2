using System;
using Dapper;
using System.Data;
using System.Threading.Tasks;
using MajaniIPT102Repository.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace MajaniIPT102Repository;

public class Repository : IRepository
{
	private readonly IConfiguration _configuration;
	public Repository(IConfiguration configuration)
	{
		_configuration = configuration;
	}
	public async Task<IEnumerable<Room>> GetDataAsync<Room>(
		string connectionName,
		string storedProcedure,
		DynamicParameters parameters = null)
	{

		var connectionString = _configuration.GetConnectionString(connectionName);
		using var connection = new SqlConnection(connectionString);

		return await connection.QueryAsync<Room>(
			storedProcedure,
			param: parameters,
			commandType: CommandType.StoredProcedure
			);
	}

	public async Task<bool> SaveDataAsync(
		string connectionName,
		string storedProcedure,
		DynamicParameters parameters = null)
	{
		var connectionString = _configuration.GetConnectionString(connectionName);

		using var connection = new SqlConnection(connectionString);

		var rowsAffected = await connection.ExecuteAsync(
			storedProcedure,
			param: parameters,
			commandType: CommandType.StoredProcedure
		);

		return rowsAffected > 0;
	}
}
