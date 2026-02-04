using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MajaniIPT102Domain.Models;

namespace MajaniIPT102Domain.Queries;

public interface IGetRoomByNumber
{
	Task<RoomModel?> ExecuteAsync(string number);
}
