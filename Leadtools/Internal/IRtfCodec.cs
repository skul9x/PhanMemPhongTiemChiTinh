using System;

namespace Leadtools.Internal
{
	// Token: 0x02000309 RID: 777
	internal interface IRtfCodec
	{
		// Token: 0x06000D47 RID: 3399
		unsafe int L_GetEmfHandleFromRtf(void* pRtfFileName, int nPageNumber, void* pRtfOptions, void* pRasterizeDocOptions, void** hEmfHandle);
	}
}
