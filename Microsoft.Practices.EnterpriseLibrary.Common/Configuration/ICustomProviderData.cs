using System;
using System.Collections.Specialized;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200002E RID: 46
	public interface ICustomProviderData
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600011B RID: 283
		string Name { get; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600011C RID: 284
		NameValueCollection Attributes { get; }
	}
}
