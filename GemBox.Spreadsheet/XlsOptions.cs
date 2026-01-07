using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000145 RID: 325
	[Flags]
	public enum XlsOptions
	{
		// Token: 0x04000766 RID: 1894
		None = 0,
		// Token: 0x04000767 RID: 1895
		PreserveGlobalRecords = 1,
		// Token: 0x04000768 RID: 1896
		PreserveWorksheetRecords = 2,
		// Token: 0x04000769 RID: 1897
		PreserveSummaries = 4,
		// Token: 0x0400076A RID: 1898
		PreserveMacros = 8,
		// Token: 0x0400076B RID: 1899
		PreserveAll = 15
	}
}
