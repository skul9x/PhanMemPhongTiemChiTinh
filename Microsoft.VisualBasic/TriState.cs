using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates a Boolean value or whether the default should be used when calling number-formatting functions.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200004E RID: 78
	public enum TriState
	{
		/// <summary>
		///               False. The numeric value of this member is 0.
		///           </summary>
		// Token: 0x040001DF RID: 479
		False,
		/// <summary>
		///               True. The numeric value of this member is -1.
		///           </summary>
		// Token: 0x040001E0 RID: 480
		True = -1,
		/// <summary>
		///               Default setting. The numeric value of this member is -2.
		///           </summary>
		// Token: 0x040001E1 RID: 481
		UseDefault = -2
	}
}
