using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MajaniIPT102Domain.Models;
using MajaniIPT102Repository.Interfaces;
using MajaniIPT102Framework.Extensions;
using MajaniIPT102Domain.Queries;

namespace MajaniIPT102Framework.Queries;

public class GetRoomByNumber : IGetRoomByNumber
{

	private readonly string _connectionName = "Default Connection";
	private readonly string _storedProcedure;
	private readonly IRepository _repository;

	public GetRoomByNumber(IRepository repository)
	{
		_storedProcedure = "[dbo].[GetRoomByNumber]";
		_repository = repository;
	}

	public async Task<RoomModel?> ExecuteAsync(string roomNumber)
	{
		var parameters = roomNumber.ToDynamicParameters("RoomNumber");
		var result = await _repository.GetDataAsync<RoomModel>(_connectionName, _storedProcedure, parameters);
		return result.FirstOrDefault();
	}
}
