using System;

namespace Leadtools.Internal
{
	// Token: 0x02000301 RID: 769
	internal interface IAbiDecoderEncoder
	{
		// Token: 0x06000D1B RID: 3355
		unsafe int L_DecodeABIC(byte* pInputData, long nLength, byte** ppOutputData, int nAlign, int nWidth, int nHeight, int bBiLevel);

		// Token: 0x06000D1C RID: 3356
		unsafe int L_EncodeABIC(byte* pInputData, int nAlign, int nWidth, int nHeight, byte** ppOutputData, long* pnLength, int bBiLevel);
	}
}
