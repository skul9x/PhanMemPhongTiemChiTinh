using System;
using Leadtools.Internal;

// Token: 0x0200021E RID: 542
internal class USE_LTCLR_NAMEColorConverterContainer
{
	// Token: 0x060002EB RID: 747 RVA: 0x0001B1E0 File Offset: 0x0001A5E0
	// Note: this type is marked as 'beforefieldinit'.
	static USE_LTCLR_NAMEColorConverterContainer()
	{
		int num = 0;
		if (0 < USE_LTCLR_NAMEColorConverterContainer.clrLoaders.Length)
		{
			do
			{
				USE_LTCLR_NAMEColorConverterContainer.clrLoaders[num] = new L_DllLoader<IColorConversionInternal>();
				num++;
			}
			while (num < USE_LTCLR_NAMEColorConverterContainer.clrLoaders.Length);
		}
	}

	// Token: 0x040004C3 RID: 1219
	public static L_DllLoader<IColorConversionInternal>[] clrLoaders = new L_DllLoader<IColorConversionInternal>[1];
}
