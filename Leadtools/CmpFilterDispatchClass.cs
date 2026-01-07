using System;
using Leadtools.Internal;

// Token: 0x0200043D RID: 1085
internal class CmpFilterDispatchClass
{
	// Token: 0x06000E86 RID: 3718 RVA: 0x000DC05C File Offset: 0x000DB45C
	// Note: this type is marked as 'beforefieldinit'.
	static CmpFilterDispatchClass()
	{
		int num = 0;
		if (0 < CmpFilterDispatchClass.g_aFilters.Length)
		{
			do
			{
				CmpFilterDispatchClass.g_aFilters[num] = new L_DllLoader<ICodecLoadSaveBuffer>();
				num++;
			}
			while (num < CmpFilterDispatchClass.g_aFilters.Length);
		}
	}

	// Token: 0x04000C4D RID: 3149
	public static L_DllLoader<ICodecLoadSaveBuffer>[] g_aFilters = new L_DllLoader<ICodecLoadSaveBuffer>[2];
}
