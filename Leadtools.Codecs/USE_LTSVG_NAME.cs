using System;
using Leadtools.Internal;

// Token: 0x020003B8 RID: 952
internal class USE_LTSVG_NAME
{
	// Token: 0x06000B10 RID: 2832 RVA: 0x00041ECC File Offset: 0x000412CC
	// Note: this type is marked as 'beforefieldinit'.
	static USE_LTSVG_NAME()
	{
		int num = 0;
		if (0 < USE_LTSVG_NAME.ltsvgLoaders.Length)
		{
			do
			{
				USE_LTSVG_NAME.ltsvgLoaders[num] = new L_DllLoader<ISvg>();
				num++;
			}
			while (num < USE_LTSVG_NAME.ltsvgLoaders.Length);
		}
	}

	// Token: 0x040009B6 RID: 2486
	public static L_DllLoader<ISvg>[] ltsvgLoaders = new L_DllLoader<ISvg>[1];
}
