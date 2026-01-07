using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Returns a reference to and information about the current Visual Basic host window. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x0200007C RID: 124
	[EditorBrowsable(EditorBrowsableState.Never)]
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.SharedState)]
	public sealed class HostServices
	{
		/// <summary>
		///               Gets the current Visual Basic host object.
		///           </summary>
		/// <returns>
		///               A <see cref="P:Microsoft.VisualBasic.CompilerServices.HostServices.VBHost" /> object that returns a reference to and information about the current Visual Basic host window. 
		///           </returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x000175E4 File Offset: 0x000165E4
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x000175F8 File Offset: 0x000165F8
		public static IVbHost VBHost
		{
			get
			{
				return HostServices.m_host;
			}
			set
			{
				HostServices.m_host = value;
			}
		}

		// Token: 0x04000354 RID: 852
		private static IVbHost m_host;
	}
}
