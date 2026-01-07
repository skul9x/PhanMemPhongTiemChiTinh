using System;
using Leadtools.Internal;

// Token: 0x020003B9 RID: 953
internal class USE_LTPDF_NAME
{
	// Token: 0x06000B12 RID: 2834 RVA: 0x00042128 File Offset: 0x00041528
	// Note: this type is marked as 'beforefieldinit'.
	static USE_LTPDF_NAME()
	{
		int num = 0;
		if (0 < USE_LTPDF_NAME.ltpdfLoaders.Length)
		{
			do
			{
				USE_LTPDF_NAME.ltpdfLoaders[num] = new L_DllLoader<IPdfCodec>();
				num++;
			}
			while (num < USE_LTPDF_NAME.ltpdfLoaders.Length);
		}
	}

	// Token: 0x040009B7 RID: 2487
	public static L_DllLoader<IPdfCodec>[] ltpdfLoaders = new L_DllLoader<IPdfCodec>[1];
}
