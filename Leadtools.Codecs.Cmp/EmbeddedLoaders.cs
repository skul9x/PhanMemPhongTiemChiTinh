using System;
using Leadtools.Internal;

// Token: 0x02000279 RID: 633
internal class EmbeddedLoaders
{
	// Token: 0x06000329 RID: 809 RVA: 0x0004B214 File Offset: 0x0004A614
	// Note: this type is marked as 'beforefieldinit'.
	static EmbeddedLoaders()
	{
		int num = 0;
		if (0 < EmbeddedLoaders.g_aLoaders.Length)
		{
			do
			{
				EmbeddedLoaders.g_aLoaders[num] = new L_DllLoader<ICodec>();
				num++;
			}
			while (num < EmbeddedLoaders.g_aLoaders.Length);
		}
	}

	// Token: 0x04000556 RID: 1366
	public static L_DllLoader<ICodec>[] g_aLoaders = new L_DllLoader<ICodec>[12];
}
