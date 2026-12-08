using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities.Enums
{
	public enum DeliveryFailReason
	{
		//Evde yok
		NotAtHome = 1,

		//Yanlış adres
		WrongAddress = 2,

		//sipariş hasarlı/yırtık vs veya hatalı
		Damaged = 3,

		//alıcı reddeti
		Rejected = 4

	}
}
