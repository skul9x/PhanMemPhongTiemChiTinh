using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               The Globals module contains script engine functions. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200005E RID: 94
	[StandardModule]
	public sealed class Globals
	{
		/// <summary>
		///               Returns a String representing the runtime currently in use.
		///           </summary>
		/// <returns>
		///               Returns a String representing the runtime currently in use.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000FA70 File Offset: 0x0000EA70
		public static string ScriptEngine
		{
			get
			{
				return "VB";
			}
		}

		/// <summary>
		///               Returns an Integer containing the major version number of the runtime currently in use.
		///           </summary>
		/// <returns>
		///               Returns an Integer containing the major version number of the runtime currently in use.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000FA84 File Offset: 0x0000EA84
		public static int ScriptEngineMajorVersion
		{
			get
			{
				return 8;
			}
		}

		/// <summary>
		///               Returns an Integer containing the minor version number of the runtime currently in use.
		///           </summary>
		/// <returns>
		///               Returns an Integer containing the minor version number of the runtime currently in use.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000FA94 File Offset: 0x0000EA94
		public static int ScriptEngineMinorVersion
		{
			get
			{
				return 0;
			}
		}

		/// <summary>
		///               Returns an Integer containing the build version number of the runtime currently in use.
		///           </summary>
		/// <returns>
		///               Returns an Integer containing the build version number of the runtime currently in use.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000FAA4 File Offset: 0x0000EAA4
		public static int ScriptEngineBuildVersion
		{
			get
			{
				return 50727;
			}
		}
	}
}
