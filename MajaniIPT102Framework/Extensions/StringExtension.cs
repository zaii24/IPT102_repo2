using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Dapper;

namespace MajaniIPT102Framework.Extensions;

public static class StringExtension
{

	public static DynamicParameters ToDynamicParameters(this string roomNumber, string name)
	{
		var parameters = new DynamicParameters();
		parameters.Add($"@{name}", roomNumber, DbType.String, ParameterDirection.Input);
		return parameters;
	}
}
