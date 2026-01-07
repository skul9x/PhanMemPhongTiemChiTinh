using System;

namespace Leadtools.Internal
{
	// Token: 0x020002FE RID: 766
	internal interface IDecompressZip
	{
		// Token: 0x06000CCD RID: 3277
		unsafe int L_StartDecompressZip(void** phHandle, byte* pCompressedData, uint uCompressedDataSize);

		// Token: 0x06000CCE RID: 3278
		unsafe int L_DecompressZip(void* hHandle, byte* pUncompressedBuffer, uint uUncompressedBufferSize);

		// Token: 0x06000CCF RID: 3279
		unsafe int L_StopDecompressZip(void* hHandle);
	}
}
