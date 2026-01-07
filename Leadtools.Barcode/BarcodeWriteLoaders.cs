using System;
using Leadtools.Internal;

// Token: 0x02000270 RID: 624
internal class BarcodeWriteLoaders
{
	// Token: 0x0600062C RID: 1580 RVA: 0x0001F57C File Offset: 0x0001E97C
	// Note: this type is marked as 'beforefieldinit'.
	static BarcodeWriteLoaders()
	{
		int num = 0;
		if (0 < BarcodeWriteLoaders.barcodeWriteLoaders.Length)
		{
			do
			{
				BarcodeWriteLoaders.barcodeWriteLoaders[num] = new L_DllLoader<IBarcodeWrite>();
				num++;
			}
			while (num < BarcodeWriteLoaders.barcodeWriteLoaders.Length);
		}
	}

	// Token: 0x04000808 RID: 2056
	public static L_DllLoader<IBarcodeWrite>[] barcodeWriteLoaders = new L_DllLoader<IBarcodeWrite>[7];
}
