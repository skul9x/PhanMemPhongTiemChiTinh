using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates the window style to use for the invoked program when calling the Shell function.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000046 RID: 70
	public enum AppWinStyle : short
	{
		/// <summary>
		///               Window is hidden and focus is passed to the hidden window. This member is equivalent to the Visual Basic constant vbHide.
		///           </summary>
		// Token: 0x040001A8 RID: 424
		Hide,
		/// <summary>
		///               Window has focus and is restored to its original size and position. This member is equivalent to the Visual Basic constant vbNormalFocus.
		///           </summary>
		// Token: 0x040001A9 RID: 425
		NormalFocus,
		/// <summary>
		///               Window is displayed as an icon with focus. This member is equivalent to the Visual Basic constant vbMinimizedFocus.
		///           </summary>
		// Token: 0x040001AA RID: 426
		MinimizedFocus,
		/// <summary>
		///               Window is maximized with focus. This member is equivalent to the Visual Basic constant vbMaximizedFocus.
		///           </summary>
		// Token: 0x040001AB RID: 427
		MaximizedFocus,
		/// <summary>
		///               Window is restored to its most recent size and position. The currently active window remains active. This member is equivalent to the Visual Basic constant vbNormalNoFocus.
		///           </summary>
		// Token: 0x040001AC RID: 428
		NormalNoFocus,
		/// <summary>
		///               Window is displayed as an icon. The currently active window remains active. This member is equivalent to the Visual Basic constant vbMinimizedNoFocus.
		///           </summary>
		// Token: 0x040001AD RID: 429
		MinimizedNoFocus = 6
	}
}
