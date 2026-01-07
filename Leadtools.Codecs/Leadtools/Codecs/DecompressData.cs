using System;

namespace Leadtools.Codecs
{
	// Token: 0x0200021C RID: 540
	internal class DecompressData
	{
		// Token: 0x060007C4 RID: 1988 RVA: 0x0001051C File Offset: 0x0000F91C
		public unsafe DecompressData(void* decompressContext, _BITMAPHANDLE* bitmapHandle)
		{
			this.DecompressHandle = decompressContext;
			this.BitmapHandle = bitmapHandle;
		}

		// Token: 0x04000803 RID: 2051
		public unsafe void* DecompressHandle;

		// Token: 0x04000804 RID: 2052
		public unsafe _BITMAPHANDLE* BitmapHandle;
	}
}
