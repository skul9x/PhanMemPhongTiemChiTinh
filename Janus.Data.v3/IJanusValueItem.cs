using System;
using System.Drawing;

namespace Janus.Data
{
	// Token: 0x0200002F RID: 47
	public interface IJanusValueItem
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600059E RID: 1438
		object DataRow { get; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600059F RID: 1439
		// (set) Token: 0x060005A0 RID: 1440
		object Value { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060005A1 RID: 1441
		// (set) Token: 0x060005A2 RID: 1442
		string Text { get; set; }

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060005A3 RID: 1443
		// (set) Token: 0x060005A4 RID: 1444
		Image Image { get; set; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060005A5 RID: 1445
		// (set) Token: 0x060005A6 RID: 1446
		int ImageIndex { get; set; }
	}
}
