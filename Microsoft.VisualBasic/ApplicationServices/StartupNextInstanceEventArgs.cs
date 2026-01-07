using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides data for the My.Application.StartupNextInstance event. 
	///           </summary>
	// Token: 0x0200000D RID: 13
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class StartupNextInstanceEventArgs : EventArgs
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupNextInstanceEventArgs" /> class.
		///           </summary>
		/// <param name="args">
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> object that contains the command-line arguments of the subsequent application instance.
		///           </param>
		/// <param name="bringToForegroundFlag">
		///               A <see cref="T:System.Boolean" /> that indicates whether the first application instance should be brought to the foreground upon exiting the exception handler.
		///           </param>
		// Token: 0x06000034 RID: 52 RVA: 0x00002828 File Offset: 0x00001828
		public StartupNextInstanceEventArgs(ReadOnlyCollection<string> args, bool bringToForegroundFlag)
		{
			if (args == null)
			{
				args = new ReadOnlyCollection<string>(null);
			}
			this.m_CommandLine = args;
			this.m_BringToForeground = bringToForegroundFlag;
		}

		/// <summary>
		///               Indicates whether the first application instance should be brought to the foreground upon exiting the exception handler.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Boolean" /> that indicates whether the first application instance should be brought to the foreground upon exiting the exception handler.
		///           </returns>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000284C File Offset: 0x0000184C
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002860 File Offset: 0x00001860
		public bool BringToForeground
		{
			get
			{
				return this.m_BringToForeground;
			}
			set
			{
				this.m_BringToForeground = value;
			}
		}

		/// <summary>
		///               Gets the command-line arguments of the subsequent application instance.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> object that contains the command-line arguments of the subsequent application instance.
		///           </returns>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000286C File Offset: 0x0000186C
		public ReadOnlyCollection<string> CommandLine
		{
			get
			{
				return this.m_CommandLine;
			}
		}

		// Token: 0x0400001D RID: 29
		private bool m_BringToForeground;

		// Token: 0x0400001E RID: 30
		private ReadOnlyCollection<string> m_CommandLine;
	}
}
