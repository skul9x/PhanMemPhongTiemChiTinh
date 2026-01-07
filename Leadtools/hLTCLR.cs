using System;
using Leadtools.Internal;

// Token: 0x020003DC RID: 988
internal class hLTCLR
{
	// Token: 0x06000E84 RID: 3716 RVA: 0x00051AFC File Offset: 0x00050EFC
	// Note: this type is marked as 'beforefieldinit'.
	static hLTCLR()
	{
		int num = 0;
		if (0 < hLTCLR.Loader.Length)
		{
			do
			{
				hLTCLR.Loader[num] = new L_DllLoader<IColorConversionInternal>();
				num++;
			}
			while (num < hLTCLR.Loader.Length);
		}
	}

	// Token: 0x04000C37 RID: 3127
	public static L_DllLoader<IColorConversionInternal>[] Loader = new L_DllLoader<IColorConversionInternal>[1];
}
