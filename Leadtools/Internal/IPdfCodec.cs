using System;

namespace Leadtools.Internal
{
	// Token: 0x0200030D RID: 781
	internal interface IPdfCodec
	{
		// Token: 0x06000D4B RID: 3403
		int L_GetRasterPdfInfo(IntPtr pszPdfFileName, int nPageNumber, IntPtr pRasterPdfInfo);

		// Token: 0x06000D4C RID: 3404
		unsafe int L_PdfToSvgFile(char* pszFileName, sbyte* pszPassword, char* pszSvgFileName, int nPageNumber, int nResolution, _LOADSVGOPTIONS* pLoadSvgOptions);

		// Token: 0x06000D4D RID: 3405
		unsafe int L_PdfGetRasterType(char* pszFileName, sbyte* pszPassword, int nFirstPage, int nLastPage, uint* puType);
	}
}
