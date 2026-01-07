using System;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Indicates which condition should cause a Windows Forms application to shut down.
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200000A RID: 10
	public enum ShutdownMode
	{
		/// <summary>
		///               Shut down when the main form closes.
		///           </summary>
		// Token: 0x04000019 RID: 25
		AfterMainFormCloses,
		/// <summary>
		///               Shut down only after the last form closes.
		///           </summary>
		// Token: 0x0400001A RID: 26
		AfterAllFormsClose
	}
}
