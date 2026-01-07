using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200000F RID: 15
	public interface IBuilderAware
	{
		// Token: 0x0600005F RID: 95
		void OnBuiltUp(object buildKey);

		// Token: 0x06000060 RID: 96
		void OnTearingDown();
	}
}
