using System;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               Indicates which buttons to display when calling the MsgBox function.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000058 RID: 88
	[Flags]
	public enum MsgBoxStyle
	{
		/// <summary>OK button only (default). This member is equivalent to the Visual Basic constant vbOKOnly.
		///           </summary>
		// Token: 0x04000213 RID: 531
		OkOnly = 0,
		/// <summary>OK and Cancel buttons. This member is equivalent to the Visual Basic constant vbOKCancel.
		///           </summary>
		// Token: 0x04000214 RID: 532
		OkCancel = 1,
		/// <summary>Abort, Retry, and Ignore buttons. This member is equivalent to the Visual Basic constant vbAbortRetryIgnore.
		///           </summary>
		// Token: 0x04000215 RID: 533
		AbortRetryIgnore = 2,
		/// <summary>Yes, No, and Cancel buttons. This member is equivalent to the Visual Basic constant vbYesNoCancel.
		///           </summary>
		// Token: 0x04000216 RID: 534
		YesNoCancel = 3,
		/// <summary>Yes and No buttons. This member is equivalent to the Visual Basic constant vbYesNo.
		///           </summary>
		// Token: 0x04000217 RID: 535
		YesNo = 4,
		/// <summary>Retry and Cancel buttons. This member is equivalent to the Visual Basic constant vbRetryCancel.
		///           </summary>
		// Token: 0x04000218 RID: 536
		RetryCancel = 5,
		/// <summary>
		///               Critical message. This member is equivalent to the Visual Basic constant vbCritical.
		///           </summary>
		// Token: 0x04000219 RID: 537
		Critical = 16,
		/// <summary>
		///               Warning query. This member is equivalent to the Visual Basic constant vbQuestion.
		///           </summary>
		// Token: 0x0400021A RID: 538
		Question = 32,
		/// <summary>
		///               Warning message. This member is equivalent to the Visual Basic constant vbExclamation.
		///           </summary>
		// Token: 0x0400021B RID: 539
		Exclamation = 48,
		/// <summary>
		///               Information message. This member is equivalent to the Visual Basic constant vbInformation.
		///           </summary>
		// Token: 0x0400021C RID: 540
		Information = 64,
		/// <summary>
		///               First button is default. This member is equivalent to the Visual Basic constant vbDefaultButton1.
		///           </summary>
		// Token: 0x0400021D RID: 541
		DefaultButton1 = 0,
		/// <summary>
		///               Second button is default. This member is equivalent to the Visual Basic constant vbDefaultButton2.
		///           </summary>
		// Token: 0x0400021E RID: 542
		DefaultButton2 = 256,
		/// <summary>
		///               Third button is default. This member is equivalent to the Visual Basic constant vbDefaultButton3.
		///           </summary>
		// Token: 0x0400021F RID: 543
		DefaultButton3 = 512,
		/// <summary>
		///               Application modal message box. This member is equivalent to the Visual Basic constant vbApplicationModal.
		///           </summary>
		// Token: 0x04000220 RID: 544
		ApplicationModal = 0,
		/// <summary>
		///               System modal message box. This member is equivalent to the Visual Basic constant vbSystemModal.
		///           </summary>
		// Token: 0x04000221 RID: 545
		SystemModal = 4096,
		/// <summary>
		///               Help text. This member is equivalent to the Visual Basic constant vbMsgBoxHelp.
		///           </summary>
		// Token: 0x04000222 RID: 546
		MsgBoxHelp = 16384,
		/// <summary>
		///               Right-aligned text. This member is equivalent to the Visual Basic constant vbMsgBoxRight.
		///           </summary>
		// Token: 0x04000223 RID: 547
		MsgBoxRight = 524288,
		/// <summary>
		///               Right-to-left reading text (Hebrew and Arabic systems). This member is equivalent to the Visual Basic constant vbMsgBoxRtlReading.
		///           </summary>
		// Token: 0x04000224 RID: 548
		MsgBoxRtlReading = 1048576,
		/// <summary>
		///               Foreground message box window. This member is equivalent to the Visual Basic constant vbMsgBoxSetForeground.
		///           </summary>
		// Token: 0x04000225 RID: 549
		MsgBoxSetForeground = 65536
	}
}
