using System;
using Leadtools.Internal;

// Token: 0x020003C6 RID: 966
internal class LoadersClass
{
	// Token: 0x06000B14 RID: 2836 RVA: 0x000439FC File Offset: 0x00042DFC
	// Note: this type is marked as 'beforefieldinit'.
	static LoadersClass()
	{
		int num = 0;
		do
		{
			LoadersClass.Loaders[num] = new L_DllLoader<ICodec>();
			num++;
		}
		while (num < 110);
	}

	// Token: 0x040009BB RID: 2491
	public static L_DllLoader<ICodec>[] Loaders = new L_DllLoader<ICodec>[110];
}
