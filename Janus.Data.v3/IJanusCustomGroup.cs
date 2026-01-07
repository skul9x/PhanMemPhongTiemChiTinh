using System;

namespace Janus.Data
{
	// Token: 0x02000033 RID: 51
	public interface IJanusCustomGroup
	{
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005BB RID: 1467
		IJanusCustomGroupRowCollection GroupRows { get; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060005BC RID: 1468
		// (set) Token: 0x060005BD RID: 1469
		string Key { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060005BE RID: 1470
		// (set) Token: 0x060005BF RID: 1471
		CustomGroupType CustomGroupType { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060005C0 RID: 1472
		// (set) Token: 0x060005C1 RID: 1473
		IJanusField[] CompositeFields { get; set; }
	}
}
