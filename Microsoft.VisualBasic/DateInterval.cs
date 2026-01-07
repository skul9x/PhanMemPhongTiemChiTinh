using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates how to determine and format date intervals when calling date-related functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200004F RID: 79
	public enum DateInterval
	{
		/// <summary>
		///               Year
		///           </summary>
		// Token: 0x040001E3 RID: 483
		Year,
		/// <summary>
		///               Quarter of year (1 through 4)
		///           </summary>
		// Token: 0x040001E4 RID: 484
		Quarter,
		/// <summary>
		///               Month (1 through 12)
		///           </summary>
		// Token: 0x040001E5 RID: 485
		Month,
		/// <summary>
		///               Day of year (1 through 366)
		///           </summary>
		// Token: 0x040001E6 RID: 486
		DayOfYear,
		/// <summary>
		///               Day of month (1 through 31)
		///           </summary>
		// Token: 0x040001E7 RID: 487
		Day,
		/// <summary>
		///               Week of year (1 through 53)
		///           </summary>
		// Token: 0x040001E8 RID: 488
		WeekOfYear,
		/// <summary>
		///               Day of week (1 through 7)
		///           </summary>
		// Token: 0x040001E9 RID: 489
		Weekday,
		/// <summary>
		///               Hour (1 through 24)
		///           </summary>
		// Token: 0x040001EA RID: 490
		Hour,
		/// <summary>
		///               Minute (1 through 60)
		///           </summary>
		// Token: 0x040001EB RID: 491
		Minute,
		/// <summary>
		///               Second (1 through 60)
		///           </summary>
		// Token: 0x040001EC RID: 492
		Second
	}
}
