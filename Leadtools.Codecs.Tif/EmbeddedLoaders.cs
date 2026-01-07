using System;
using Leadtools.Internal;

// Token: 0x02000154 RID: 340
internal class EmbeddedLoaders
{
	// Token: 0x060002E7 RID: 743 RVA: 0x00001000 File Offset: 0x00000400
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

	// Token: 0x0400047B RID: 1147
	public static L_DllLoader<ICodec>[] g_aLoaders = new L_DllLoader<ICodec>[12];
}
