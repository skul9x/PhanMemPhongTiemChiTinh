using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates the first week of the year to use when calling date-related functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200004C RID: 76
	public enum FirstWeekOfYear
	{
		/// <summary>
		///               The day of the week specified in your system settings as the first day of the week This member is equivalent to the Visual Basic constant vbUseSystem.
		///           </summary>
		// Token: 0x040001CE RID: 462
		System,
		/// <summary>
		///               The week in which January 1 occurs (default) This member is equivalent to the Visual Basic constant vbFirstJan1.
		///           </summary>
		// Token: 0x040001CF RID: 463
		Jan1,
		/// <summary>
		///               The first week that has at least four days in the new year This member is equivalent to the Visual Basic constant vbFirstFourDays.
		///           </summary>
		// Token: 0x040001D0 RID: 464
		FirstFourDays,
		/// <summary>
		///               The first full week of the year This member is equivalent to the Visual Basic constant vbFirstFullWeek.
		///           </summary>
		// Token: 0x040001D1 RID: 465
		FirstFullWeek
	}
}
