using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Instrumentation
{
	// Token: 0x02000018 RID: 24
	public abstract class DataEvent : BaseWmiEvent
	{
		// Token: 0x0600007A RID: 122 RVA: 0x000035E9 File Offset: 0x000025E9
		protected DataEvent(string instanceName)
		{
			this.instanceName = instanceName;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000035F8 File Offset: 0x000025F8
		public string InstanceName
		{
			get
			{
				return this.instanceName;
			}
		}

		// Token: 0x0400001A RID: 26
		private string instanceName;
	}
}
