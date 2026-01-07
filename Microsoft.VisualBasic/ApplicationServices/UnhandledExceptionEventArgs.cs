using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides data for the My.Application.UnhandledException event. 
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200000B RID: 11
	[ComVisible(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class UnhandledExceptionEventArgs : ThreadExceptionEventArgs
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.UnhandledExceptionEventArgs" /> class.
		///           </summary>
		/// <param name="exitApplication">
		///               A <see cref="T:System.Boolean" /> that indicates whether the application should exit upon exiting the exception handler.
		///           </param>
		/// <param name="exception">
		///               The <see cref="T:System.Exception" /> that occurred. 
		///           </param>
		// Token: 0x0600002F RID: 47 RVA: 0x000027C8 File Offset: 0x000017C8
		public UnhandledExceptionEventArgs(bool exitApplication, Exception exception) : base(exception)
		{
			this.m_ExitApplication = exitApplication;
		}

		/// <summary>
		///               Indicates whether the application should exit upon exiting the exception handler.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> that indicates whether the application should exit upon exiting the exception handler.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000027D8 File Offset: 0x000017D8
		// (set) Token: 0x06000031 RID: 49 RVA: 0x000027EC File Offset: 0x000017EC
		public bool ExitApplication
		{
			get
			{
				return this.m_ExitApplication;
			}
			set
			{
				this.m_ExitApplication = value;
			}
		}

		// Token: 0x0400001B RID: 27
		private bool m_ExitApplication;
	}
}
