using System;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000017 RID: 23
	public interface IObjectWithNameAndType : IObjectWithName
	{
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A3 RID: 163
		Type Type { get; }
	}
}
