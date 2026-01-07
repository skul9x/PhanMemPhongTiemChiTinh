using System;

namespace Leadtools.Internal
{
	// Token: 0x020002FC RID: 764
	internal interface ICodecLoadSaveBuffer
	{
		// Token: 0x06000CC7 RID: 3271
		unsafe int fltLoadBuffer(byte* pInput, ulong nLength, byte* pOutput, int nFormat, int nWidth, int nHeight, uint nBitsPerPixel, void* pLeadHdr, uint uFlags);

		// Token: 0x06000CC8 RID: 3272
		unsafe int fltSaveBuffer(byte* pInput, void* pbiInput, byte* pOutput, ulong* pdwSize, int nQFactor, uint uFlags, uint nFormat, byte* pTopBuffer, int nTopBufferHeight);
	}
}
