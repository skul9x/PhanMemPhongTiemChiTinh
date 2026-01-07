using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000157 RID: 343
	[Flags]
	internal enum WorksheetWindowOptions : ushort
	{
		// Token: 0x040007AA RID: 1962
		ShowFormulas = 1,
		// Token: 0x040007AB RID: 1963
		ShowGridLines = 2,
		// Token: 0x040007AC RID: 1964
		ShowSheetHeaders = 4,
		// Token: 0x040007AD RID: 1965
		FrozenPanes = 8,
		// Token: 0x040007AE RID: 1966
		ShowZeroValues = 16,
		// Token: 0x040007AF RID: 1967
		DefaultGridLineColor = 32,
		// Token: 0x040007B0 RID: 1968
		ColumnsFromRightToLeft = 64,
		// Token: 0x040007B1 RID: 1969
		ShowOutlineSymbols = 128,
		// Token: 0x040007B2 RID: 1970
		FrozenNoSplit = 256,
		// Token: 0x040007B3 RID: 1971
		SheetSelected = 512,
		// Token: 0x040007B4 RID: 1972
		SheetVisible = 1024,
		// Token: 0x040007B5 RID: 1973
		ShowInPageBreakPreview = 2048
	}
}
