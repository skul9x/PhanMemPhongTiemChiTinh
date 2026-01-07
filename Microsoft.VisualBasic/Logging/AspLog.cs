using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web;

namespace Microsoft.VisualBasic.Logging
{
	/// <summary>
	///               Provides a property and methods for writing event and exception information to the application's log listeners.
	///           </summary>
	// Token: 0x020000D8 RID: 216
	[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.ExternalProcessMgmt)]
	public class AspLog : Log
	{
		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Logging.AspLog" /> class. 
		///           </summary>
		// Token: 0x06000820 RID: 2080 RVA: 0x0003DB74 File Offset: 0x0003CB74
		public AspLog()
		{
		}

		/// <summary>
		///               Initializes a new instance of the <see cref="T:Microsoft.VisualBasic.Logging.AspLog" /> class. 
		///           </summary>
		/// <param name="name">
		///   <see cref="T:System.String" />. The name to give to the <see cref="P:Microsoft.VisualBasic.Logging.Log.TraceSource" /> property object.
		///           </param>
		// Token: 0x06000821 RID: 2081 RVA: 0x0003DB7C File Offset: 0x0003CB7C
		public AspLog(string name) : base(name)
		{
		}

		/// <summary>
		///               Creates a new <see cref="T:Microsoft.VisualBasic.Logging.FileLogTraceListener" /> and adds it to the <see cref="P:System.Diagnostics.TraceSource.Listeners" /> collection.
		///           </summary>
		// Token: 0x06000822 RID: 2082 RVA: 0x0003DB88 File Offset: 0x0003CB88
		protected internal override void InitializeWithDefaultsSinceNoConfigExists()
		{
			this.TraceSource.Listeners.Add(new WebPageTraceListener());
			this.TraceSource.Switch.Level = SourceLevels.Information;
		}
	}
}
