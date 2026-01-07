using System;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200007D RID: 125
	public enum WdReferenceKind
	{
		// Token: 0x04000733 RID: 1843
		wdContentText = -1,
		// Token: 0x04000734 RID: 1844
		wdNumberRelativeContext = -2,
		// Token: 0x04000735 RID: 1845
		wdNumberNoContext = -3,
		// Token: 0x04000736 RID: 1846
		wdNumberFullContext = -4,
		// Token: 0x04000737 RID: 1847
		wdEntireCaption = 2,
		// Token: 0x04000738 RID: 1848
		wdOnlyLabelAndNumber,
		// Token: 0x04000739 RID: 1849
		wdOnlyCaptionText,
		// Token: 0x0400073A RID: 1850
		wdFootnoteNumber,
		// Token: 0x0400073B RID: 1851
		wdEndnoteNumber,
		// Token: 0x0400073C RID: 1852
		wdPageNumber,
		// Token: 0x0400073D RID: 1853
		wdPosition = 15,
		// Token: 0x0400073E RID: 1854
		wdFootnoteNumberFormatted,
		// Token: 0x0400073F RID: 1855
		wdEndnoteNumberFormatted
	}
}
