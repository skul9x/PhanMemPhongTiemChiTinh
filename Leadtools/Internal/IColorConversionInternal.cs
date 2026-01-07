using System;

namespace Leadtools.Internal
{
	// Token: 0x020002FD RID: 765
	internal interface IColorConversionInternal
	{
		// Token: 0x06000CC9 RID: 3273
		unsafe int L_ClrInit(void** pClrHandle, int nSrcFormat, int nDstFormat, IntPtr pParams);

		// Token: 0x06000CCA RID: 3274
		unsafe int L_ClrConvert(void* ClrHandle, byte* pSrc, byte* pDst, int nWidth, int nHeight, int nInAlign, int nOutAlign);

		// Token: 0x06000CCB RID: 3275
		unsafe int L_ClrFree(void* ClrHandle);

		// Token: 0x06000CCC RID: 3276
		unsafe int L_ClrGetEmbeddedProfile(int nProfileIndex, byte* pProfileData, int* pnProfileSize);
	}
}
