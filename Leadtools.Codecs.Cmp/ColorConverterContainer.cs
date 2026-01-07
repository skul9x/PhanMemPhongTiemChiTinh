using System;
using Leadtools.Internal;

// Token: 0x02000270 RID: 624
internal class ColorConverterContainer
{
	// Token: 0x06000327 RID: 807 RVA: 0x00039060 File Offset: 0x00038460
	// Note: this type is marked as 'beforefieldinit'.
	static ColorConverterContainer()
	{
		int num = 0;
		if (0 < ColorConverterContainer.tifLoaders.Length)
		{
			do
			{
				ColorConverterContainer.tifLoaders[num] = new L_DllLoader<ITifLoadSaveRegion>();
				num++;
			}
			while (num < ColorConverterContainer.tifLoaders.Length);
		}
	}

	// Token: 0x04000554 RID: 1364
	public static L_DllLoader<ITifLoadSaveRegion>[] tifLoaders = new L_DllLoader<ITifLoadSaveRegion>[1];
}
