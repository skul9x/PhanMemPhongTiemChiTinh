using System;

namespace Leadtools.Internal
{
	// Token: 0x02000305 RID: 773
	internal interface IImageProcessingCoreFunctions
	{
		// Token: 0x06000D29 RID: 3369
		unsafe int L_ApplyModalityLUT(void* pBitmap, ushort* pLUT, void* pLUTDescriptor, uint uFlags);

		// Token: 0x06000D2A RID: 3370
		unsafe int L_ApplyLinearModalityLUT(void* pBitmap, double fIntercept, double fSlope, uint uFlags);

		// Token: 0x06000D2B RID: 3371
		unsafe int L_ApplyVOILUT(void* pBitmap, ushort* pLUT, void* pLUTDescriptor, uint uFlags);

		// Token: 0x06000D2C RID: 3372
		unsafe int L_ApplyLinearVOILUT(void* pBitmap, double fCenter, double fWidth, uint uFlags);

		// Token: 0x06000D2D RID: 3373
		unsafe int L_GetLinearVOILUT(void* pBitmap, double* pCenter, double* pWidth, uint uFlags);

		// Token: 0x06000D2E RID: 3374
		unsafe int L_CountLUTColors(void* pLUT, uint ulLLUTLen, uint* pNumberOfEntries, int* pFirstIndex, uint uFlags);

		// Token: 0x06000D2F RID: 3375
		unsafe int L_CountLUTColorsExt(void* pLUT, uint ulLLUTLen, uint* pNumberOfEntries, int* pFirstIndex, uint uFlags);

		// Token: 0x06000D30 RID: 3376
		unsafe int L_GetMinMaxVal(void* pBitmap, int* pMinVal, int* pMaxVal, uint uFlags);

		// Token: 0x06000D31 RID: 3377
		unsafe int L_ShiftBitmapData(void* pDstBitmap, void* pSrcBitmap, uint uSrcLowBit, uint uSrcHighBit, uint uDstLowBit, uint uDstBitsPerPixel, uint uFlags);
	}
}
