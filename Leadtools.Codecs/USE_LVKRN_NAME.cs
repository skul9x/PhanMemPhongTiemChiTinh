using System;
using Leadtools.Internal;

// Token: 0x020002DF RID: 735
internal class USE_LVKRN_NAME
{
	// Token: 0x06000B0E RID: 2830 RVA: 0x00033FA8 File Offset: 0x000333A8
	// Note: this type is marked as 'beforefieldinit'.
	static USE_LVKRN_NAME()
	{
		int num = 0;
		if (0 < USE_LVKRN_NAME.lvkrnLoaders.Length)
		{
			do
			{
				USE_LVKRN_NAME.lvkrnLoaders[num] = new L_DllLoader<IVector>();
				num++;
			}
			while (num < USE_LVKRN_NAME.lvkrnLoaders.Length);
		}
	}

	// Token: 0x040008F9 RID: 2297
	public static L_DllLoader<IVector>[] lvkrnLoaders = new L_DllLoader<IVector>[1];
}
