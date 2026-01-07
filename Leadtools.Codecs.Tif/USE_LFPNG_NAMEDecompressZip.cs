using System;
using Leadtools.Internal;

// Token: 0x02000206 RID: 518
internal class USE_LFPNG_NAMEDecompressZip
{
	// Token: 0x060002E9 RID: 745 RVA: 0x00005E6C File Offset: 0x0000526C
	// Note: this type is marked as 'beforefieldinit'.
	static USE_LFPNG_NAMEDecompressZip()
	{
		int num = 0;
		if (0 < USE_LFPNG_NAMEDecompressZip.lfpngLoaders.Length)
		{
			do
			{
				USE_LFPNG_NAMEDecompressZip.lfpngLoaders[num] = new L_DllLoader<IDecompressZip>();
				num++;
			}
			while (num < USE_LFPNG_NAMEDecompressZip.lfpngLoaders.Length);
		}
	}

	// Token: 0x040004C1 RID: 1217
	public static L_DllLoader<IDecompressZip>[] lfpngLoaders = new L_DllLoader<IDecompressZip>[1];
}
