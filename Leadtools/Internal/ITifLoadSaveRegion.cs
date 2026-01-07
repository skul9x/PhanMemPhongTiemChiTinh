using System;

namespace Leadtools.Internal
{
	// Token: 0x02000303 RID: 771
	internal interface ITifLoadSaveRegion
	{
		// Token: 0x06000D1F RID: 3359
		unsafe int TifSaveRegion(IntPtr pDispatch, IntPtr pHeader, IntPtr pBitmap, IntPtr pTags, uint* puIndex);

		// Token: 0x06000D20 RID: 3360
		int TifLoadRegion(IntPtr pDispatch, IntPtr pFileInfo, uint ulRgnIFD);
	}
}
