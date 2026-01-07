using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates which button was pressed on a message box, returned by the MsgBox function.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000057 RID: 87
	public enum MsgBoxResult
	{
		/// <summary>OK button was pressed. This member is equivalent to the Visual Basic constant vbOK.
		///           </summary>
		// Token: 0x0400020B RID: 523
		Ok = 1,
		/// <summary>Cancel button was pressed. This member is equivalent to the Visual Basic constant vbCancel.
		///           </summary>
		// Token: 0x0400020C RID: 524
		Cancel,
		/// <summary>Abort button was pressed. This member is equivalent to the Visual Basic constant vbAbort.
		///           </summary>
		// Token: 0x0400020D RID: 525
		Abort,
		/// <summary>Retry button was pressed. This member is equivalent to the Visual Basic constant vbRetry.
		///           </summary>
		// Token: 0x0400020E RID: 526
		Retry,
		/// <summary>Ignore button was pressed. This member is equivalent to the Visual Basic constant vbIgnore.
		///           </summary>
		// Token: 0x0400020F RID: 527
		Ignore,
		/// <summary>Yes button was pressed. This member is equivalent to the Visual Basic constant vbYes.
		///           </summary>
		// Token: 0x04000210 RID: 528
		Yes,
		/// <summary>No button was pressed. This member is equivalent to the Visual Basic constant vbNo.
		///           </summary>
		// Token: 0x04000211 RID: 529
		No
	}
}
