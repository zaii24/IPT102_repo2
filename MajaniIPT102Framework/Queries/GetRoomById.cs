using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MajaniIPT102Domain.Models;
using MajaniIPT102Repository.Interfaces;
using MajaniIPT102Framework.Extensions;

namespace MajaniIPT102Framework.Queries;

public class GetRoomById
{
	private readonly string _connectionName = "Default Connection";
	private readonly string _storedProcedure;
	private readonly IRepository _repository;

	public GetRoomById(IRepository repository)
	{
		_connectionName = "Default Connection";
		_storedProcedure = "[dbo].[GetRoomById]";
		_repository = repository;
	}

	public async Task<RoomModel?> ExecuteAsync(string id)
	{
		var parameters = id.ToDynamicParameters("ID");
		var result = await _repository.GetDataAsync<RoomModel>(_connectionName, _storedProcedure, parameters);
		return result.FirstOrDefault();
	}

}
