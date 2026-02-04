using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajaniIPT102Domain.Models;

public class RoomModel
{
	public string? RoomID { get; set; }
	public string? RoomNumber{ get; set; }
	public int Capacity { get; set; }
	public bool IsAvailable { get; set; }

}
