using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MajaniIPT102Domain.Commands;
using MajaniIPT102Domain.Models;
using MajaniIPT102Framework.Extensions;
using MajaniIPT102Repository.Interfaces;


namespace MajaniIPT102Framework.Commands
{
	public class CreateRoom : ICreateRoom
	{
		private readonly string _connectionName = "Default Connection";
		private readonly string _storedProcedure;
		private readonly IRepository _repository;
		public CreateRoom(IRepository repository)
		{
			_storedProcedure = "[dbo].[CreateRoom]";
			_repository = repository;
		}

		public async Task<bool> ExecuteAsync(RoomModel model)
		{

			var parameters = model.ToRoomDynamicParameters();
			return await _repository.SaveDataAsync(_connectionName, _storedProcedure, parameters);
		}
	}
}
