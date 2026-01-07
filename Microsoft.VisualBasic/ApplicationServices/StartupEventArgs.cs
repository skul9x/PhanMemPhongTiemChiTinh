using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides data for the My.Application.Startup event. 
	///           </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200000C RID: 12
	[ComVisible(false)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public class StartupEventArgs : CancelEventArgs
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.ApplicationServices.StartupEventArgs" /> class.
		///           </summary>
		/// <param name="args">
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> object that contains the command-line arguments of the application.
		///           </param>
		// Token: 0x06000032 RID: 50 RVA: 0x000027F8 File Offset: 0x000017F8
		public StartupEventArgs(ReadOnlyCollection<string> args)
		{
			if (args == null)
			{
				args = new ReadOnlyCollection<string>(null);
			}
			this.m_CommandLine = args;
		}

		/// <summary>
		///               Gets the command-line arguments of the application.
		///           </summary>
		/// <returns>
		///               A <see cref="T:System.Collections.ObjectModel.ReadOnlyCollection`1" /> object that contains the command-line arguments of the application.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002814 File Offset: 0x00001814
		public ReadOnlyCollection<string> CommandLine
		{
			get
			{
				return this.m_CommandLine;
			}
		}

		// Token: 0x0400001C RID: 28
		private ReadOnlyCollection<string> m_CommandLine;
	}
}
