using System;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001EE RID: 494
	[Flags]
	public enum BarcodeWriteFlags
	{
		// Token: 0x04000597 RID: 1431
		UseXModule1d = 256,
		// Token: 0x04000598 RID: 1432
		Linked = 8192,
		// Token: 0x04000599 RID: 1433
		Mode128 = 4096,
		// Token: 0x0400059A RID: 1434
		JustifyHorizontalCcenter = 32,
		// Token: 0x0400059B RID: 1435
		JustifyRight = 16,
		// Token: 0x0400059C RID: 1436
		ColumnRowAsLimits = 128,
		// Token: 0x0400059D RID: 1437
		DisableCompression = 256,
		// Token: 0x0400059E RID: 1438
		InitializationReader = 64,
		// Token: 0x0400059F RID: 1439
		MessageAppened = 32,
		// Token: 0x040005A0 RID: 1440
		Truncate = 16,
		// Token: 0x040005A1 RID: 1441
		Transparent = 1024,
		// Token: 0x040005A2 RID: 1442
		UseColors = 512,
		// Token: 0x040005A3 RID: 1443
		None = 0
	}
}
