using System;

namespace Leadtools.Internal
{
	// Token: 0x02000308 RID: 776
	internal interface IBarcodeWrite
	{
		// Token: 0x06000D40 RID: 3392
		int ltbarw_GetVersion();

		// Token: 0x06000D41 RID: 3393
		unsafe int ltbarw_Init(void* pBar, int nSize, int* pLTParam);

		// Token: 0x06000D42 RID: 3394
		unsafe int ltbarw_Write(void* pImage, void* pBar, int* pLTParam);

		// Token: 0x06000D43 RID: 3395
		unsafe int ltbarw_WriteBitmap(void* pImage, void* pBar, void* hBitmap, int* pLTParam);

		// Token: 0x06000D44 RID: 3396
		unsafe int ltbarw_WriteDib(void* pImage, void* pBar, tagBITMAPINFO* pbmi, int* pLTParam);

		// Token: 0x06000D45 RID: 3397
		unsafe int ltbarw_GetSize(void* pImage, void* pBar, int* pLTParam);

		// Token: 0x06000D46 RID: 3398
		unsafe void ltbarw_WritePassword(sbyte* pPassword);
	}
}
