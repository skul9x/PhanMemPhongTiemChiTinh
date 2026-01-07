using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates how to display dates when calling the FormatDateTime function.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000049 RID: 73
	public enum DateFormat
	{
		/// <summary>
		///               For real numbers, displays a date and time. If the number has no fractional part, displays only a date. If the number has no integer part, displays time only. Date and time display is determined by your computer's regional settings. This member is equivalent to the Visual Basic constant vbGeneralDate.
		///           </summary>
		// Token: 0x040001B7 RID: 439
		GeneralDate,
		/// <summary>
		///               Displays a date using the long-date format specified in your computer's regional settings. This member is equivalent to the Visual Basic constant vbLongDate.
		///           </summary>
		// Token: 0x040001B8 RID: 440
		LongDate,
		/// <summary>
		///               Displays a date using the short-date format specified in your computer's regional settings. This member is equivalent to the Visual Basic constant vbShortDate.
		///           </summary>
		// Token: 0x040001B9 RID: 441
		ShortDate,
		/// <summary>
		///               Displays a time using the long-time format specified in your computer's regional settings. This member is equivalent to the Visual Basic constant vbLongTime.
		///           </summary>
		// Token: 0x040001BA RID: 442
		LongTime,
		/// <summary>
		///               Displays a time using the short-time format specified in your computer's regional settings. This member is equivalent to the Visual Basic constant vbShortTime.
		///           </summary>
		// Token: 0x040001BB RID: 443
		ShortTime
	}
}
