using System;

namespace Leadtools.Internal
{
	// Token: 0x02000307 RID: 775
	internal interface IBarcodeRead
	{
		// Token: 0x06000D36 RID: 3382
		int ltbarr_GetVersion();

		// Token: 0x06000D37 RID: 3383
		unsafe int ltbarr_Init(void* pBar, int nSize, int* pLTParam);

		// Token: 0x06000D38 RID: 3384
		unsafe int ltbarr_Read(void* pImage, void* pBar, int* pLTParam);

		// Token: 0x06000D39 RID: 3385
		unsafe int ltbarr_ReadBitmap(void* pImage, void* pBar, void* hBitmap, int* pLTParam);

		// Token: 0x06000D3A RID: 3386
		unsafe int ltbarr_ReadDib(void* pImage, void* pBar, tagBITMAPINFO* pbmi, int* pLTParam);

		// Token: 0x06000D3B RID: 3387
		unsafe int ltbarr_ReadFile(void* pBar, sbyte* pFileName, int Subfile, int* pLTParam);

		// Token: 0x06000D3C RID: 3388
		unsafe void ltbarr_ReadPassword(sbyte* pPassword);

		// Token: 0x06000D3D RID: 3389
		unsafe void ltbarr_FreeMemory(void* hMem, void* pMem);

		// Token: 0x06000D3E RID: 3390
		unsafe uint ltbarr_GetStartPosition(void* pBar);

		// Token: 0x06000D3F RID: 3391
		unsafe void* ltbarr_GetNextSymbol(uint* pos);
	}
}
