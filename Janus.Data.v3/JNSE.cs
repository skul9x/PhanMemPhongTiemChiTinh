using System;

namespace Janus.Data
{
	// Token: 0x02000059 RID: 89
	internal interface JNSE
	{
		// Token: 0x060006EC RID: 1772
		void AddNode(JNSI node, bool notify);

		// Token: 0x060006ED RID: 1773
		void RemoveNode(JNSI node);

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006EE RID: 1774
		JNSF SelfReferencingManager { get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006EF RID: 1775
		JNSS ChildRows { get; }
	}
}
