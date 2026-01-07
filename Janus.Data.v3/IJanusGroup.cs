using System;

namespace Janus.Data
{
	// Token: 0x02000032 RID: 50
	public interface IJanusGroup
	{
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060005AB RID: 1451
		// (set) Token: 0x060005AC RID: 1452
		IJanusField Field { get; set; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060005AD RID: 1453
		IJanusTable Table { get; }

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060005AE RID: 1454
		// (set) Token: 0x060005AF RID: 1455
		IJanusCustomGroup CustomGroup { get; set; }

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060005B0 RID: 1456
		// (set) Token: 0x060005B1 RID: 1457
		SortOrder SortOrder { get; set; }

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060005B2 RID: 1458
		// (set) Token: 0x060005B3 RID: 1459
		GroupInterval GroupInterval { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005B4 RID: 1460
		// (set) Token: 0x060005B5 RID: 1461
		FormatMode GroupFormatMode { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005B6 RID: 1462
		// (set) Token: 0x060005B7 RID: 1463
		string GroupFormatString { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005B8 RID: 1464
		IJanusField[] Fields { get; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005B9 RID: 1465
		// (set) Token: 0x060005BA RID: 1466
		string MultipleFieldSeparator { get; set; }
	}
}
