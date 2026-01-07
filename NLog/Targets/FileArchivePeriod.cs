using System;

namespace NLog.Targets
{
	/// <summary>
	/// Modes of archiving files based on time.
	/// </summary>
	// Token: 0x0200010B RID: 267
	public enum FileArchivePeriod
	{
		/// <summary>
		/// Don't archive based on time.
		/// </summary>
		// Token: 0x0400028A RID: 650
		None,
		/// <summary>
		/// Archive every year.
		/// </summary>
		// Token: 0x0400028B RID: 651
		Year,
		/// <summary>
		/// Archive every month.
		/// </summary>
		// Token: 0x0400028C RID: 652
		Month,
		/// <summary>
		/// Archive daily.
		/// </summary>
		// Token: 0x0400028D RID: 653
		Day,
		/// <summary>
		/// Archive every hour.
		/// </summary>
		// Token: 0x0400028E RID: 654
		Hour,
		/// <summary>
		/// Archive every minute.
		/// </summary>
		// Token: 0x0400028F RID: 655
		Minute
	}
}
