using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000075 RID: 117
	[Flags]
	internal enum BorderFlags
	{
		// Token: 0x040005A3 RID: 1443
		None = 0,
		// Token: 0x040005A4 RID: 1444
		Left = 1,
		// Token: 0x040005A5 RID: 1445
		Top = 2,
		// Token: 0x040005A6 RID: 1446
		Right = 4,
		// Token: 0x040005A7 RID: 1447
		Bottom = 8,
		// Token: 0x040005A8 RID: 1448
		All = 15,
		// Token: 0x040005A9 RID: 1449
		ConnectorLeft = 16,
		// Token: 0x040005AA RID: 1450
		ConnectorTop = 32,
		// Token: 0x040005AB RID: 1451
		ConnectorRight = 64,
		// Token: 0x040005AC RID: 1452
		ConnectorBottom = 128
	}
}
