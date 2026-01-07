using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000121 RID: 289
	[Flags]
	public enum ExtractDataOptions
	{
		// Token: 0x04000659 RID: 1625
		None = 0,
		// Token: 0x0400065A RID: 1626
		StopAtFirstEmptyRow = 1,
		// Token: 0x0400065B RID: 1627
		SkipEmptyRows = 2
	}
}
