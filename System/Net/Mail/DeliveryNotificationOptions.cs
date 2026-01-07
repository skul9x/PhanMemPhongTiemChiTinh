using System;

namespace System.Net.Mail
{
	/// <summary>Describes the delivery notification options for e-mail.</summary>
	// Token: 0x0200026F RID: 623
	[Flags]
	public enum DeliveryNotificationOptions
	{
		/// <summary>No notification.</summary>
		// Token: 0x040017BE RID: 6078
		None = 0,
		/// <summary>Notify if the delivery is successful.</summary>
		// Token: 0x040017BF RID: 6079
		OnSuccess = 1,
		/// <summary>Notify if the delivery is unsuccessful.</summary>
		// Token: 0x040017C0 RID: 6080
		OnFailure = 2,
		/// <summary>Notify if the delivery is delayed</summary>
		// Token: 0x040017C1 RID: 6081
		Delay = 4,
		/// <summary>Never notify.</summary>
		// Token: 0x040017C2 RID: 6082
		Never = 134217728
	}
}
