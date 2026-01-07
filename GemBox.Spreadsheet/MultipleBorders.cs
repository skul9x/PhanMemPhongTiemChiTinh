using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200013C RID: 316
	[Flags]
	public enum MultipleBorders
	{
		// Token: 0x040006FC RID: 1788
		None = 0,
		// Token: 0x040006FD RID: 1789
		Top = 1,
		// Token: 0x040006FE RID: 1790
		Bottom = 2,
		// Token: 0x040006FF RID: 1791
		Left = 4,
		// Token: 0x04000700 RID: 1792
		Right = 8,
		// Token: 0x04000701 RID: 1793
		DiagonalUp = 16,
		// Token: 0x04000702 RID: 1794
		DiagonalDown = 32,
		// Token: 0x04000703 RID: 1795
		Horizontal = 3,
		// Token: 0x04000704 RID: 1796
		Vertical = 12,
		// Token: 0x04000705 RID: 1797
		Diagonal = 48,
		// Token: 0x04000706 RID: 1798
		Outside = 15,
		// Token: 0x04000707 RID: 1799
		All = 63
	}
}
