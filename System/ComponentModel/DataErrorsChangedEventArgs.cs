using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000531 RID: 1329
	[__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DataErrorsChangedEventArgs : EventArgs
	{
		// Token: 0x06003234 RID: 12852 RVA: 0x000E0F78 File Offset: 0x000DF178
		[__DynamicallyInvokable]
		public DataErrorsChangedEventArgs(string propertyName)
		{
			this.propertyName = propertyName;
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06003235 RID: 12853 RVA: 0x000E0F87 File Offset: 0x000DF187
		[__DynamicallyInvokable]
		public virtual string PropertyName
		{
			[__DynamicallyInvokable]
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x0400294E RID: 10574
		private readonly string propertyName;
	}
}
