using System;
using Leadtools.Internal;

// Token: 0x0200027A RID: 634
internal class USE_LTCLR_NAMEColorConverterContainer
{
	// Token: 0x0600032B RID: 811 RVA: 0x00052980 File Offset: 0x00051D80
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

	// Token: 0x04000557 RID: 1367
	public static L_DllLoader<IColorConversionInternal>[] clrLoaders = new L_DllLoader<IColorConversionInternal>[1];
}
