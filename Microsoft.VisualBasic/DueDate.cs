using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates when payments are due when calling financial methods.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000050 RID: 80
	public enum DueDate
	{
		/// <summary>
		///               Falls at the end of the date interval
		///           </summary>
		// Token: 0x040001EE RID: 494
		EndOfPeriod,
		/// <summary>
		///               Falls at the beginning of the date interval
		///           </summary>
		// Token: 0x040001EF RID: 495
		BegOfPeriod
	}
}
