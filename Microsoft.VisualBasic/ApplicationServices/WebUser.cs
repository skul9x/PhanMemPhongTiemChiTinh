using System;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;

namespace Microsoft.VisualBasic.ApplicationServices
{
	/// <summary>
	///               Provides access to the information about the current user.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000008 RID: 8
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class WebUser : User
	{
		/// <summary>
		///               Gets or sets the principal object representing the current user.
		///           </summary>
		/// <returns>
		///               An <see cref="T:System.Security.Principal.IPrincipal" /> object representing the current user.
		///           </returns>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000027A0 File Offset: 0x000017A0
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000027B8 File Offset: 0x000017B8
		protected override IPrincipal InternalPrincipal
		{
			get
			{
				return HttpContext.Current.User;
			}
			set
			{
				HttpContext.Current.User = value;
			}
		}
	}
}
