using System;

namespace Leadtools.Internal
{
	// Token: 0x0200030B RID: 779
	internal interface IHtmCodec
	{
		// Token: 0x06000D49 RID: 3401
		unsafe int L_GetEmfHandleFromHtm(void* pFileName, int nPageNumber, void* pRasterizeDocOptions, void** hEmfHandle);
	}
}
