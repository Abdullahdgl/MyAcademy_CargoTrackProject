using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities.Enums
{
	public enum CargoStatus
	{
		//Oluşturuldu
		Created = 1,

		//Gönderici şubesinde
		AtSenderBranch =2,
		
		//Transfer merkezinde
		AtTransferCenter = 3,
		
		//Varış şubesinde
		AtDestinationBranch = 4,

		//Dağıtıma çıktı
		OutForDelivery = 5,

		//Teslim edildi
		Delivered = 6,

		//Teslim edilemedi
		DeliveryFailed = 7,

		//	İade sürecinde
		ReturnInProgress = 8,

		//Göndericiye iade edildi
		ReturnedToSender = 9
	}
}
