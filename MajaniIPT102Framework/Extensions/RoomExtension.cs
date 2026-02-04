using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using MajaniIPT102Domain.Models;

namespace MajaniIPT102Framework.Extensions;

public static class RoomExtension
{

	public static DynamicParameters ToRoomDynamicParameters(this RoomModel model)
	{
		var parameters = new DynamicParameters();
		parameters.Add("@RoomID", model.RoomID, DbType.String);
		parameters.Add("@RoomNumber", model.RoomNumber, DbType.String);
		parameters.Add("@Capacity", model.Capacity, DbType.Int32);
		parameters.Add("@IsAvailable", model.IsAvailable, DbType.Boolean);
		return parameters;
	}
}
