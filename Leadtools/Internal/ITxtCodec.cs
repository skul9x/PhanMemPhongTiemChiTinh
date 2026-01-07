using System;

namespace Leadtools.Internal
{
	// Token: 0x0200030A RID: 778
	internal interface ITxtCodec
	{
		// Token: 0x06000D48 RID: 3400
		unsafe int L_GetEmfHandleFromTxt(void* pTXTFileName, int nPageNumber, void* pTXTOptions, void* pRasterizeDocOptions, void** hEmfHandle);
	}
}
