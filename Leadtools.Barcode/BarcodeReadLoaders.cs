using System;
using Leadtools.Internal;

// Token: 0x0200026F RID: 623
internal class BarcodeReadLoaders
{
	// Token: 0x0600062A RID: 1578 RVA: 0x0001F52C File Offset: 0x0001E92C
	// Note: this type is marked as 'beforefieldinit'.
	static BarcodeReadLoaders()
	{
		int num = 0;
		if (0 < BarcodeReadLoaders.barcodeReadLoaders.Length)
		{
			do
			{
				BarcodeReadLoaders.barcodeReadLoaders[num] = new L_DllLoader<IBarcodeRead>();
				num++;
			}
			while (num < BarcodeReadLoaders.barcodeReadLoaders.Length);
		}
	}

	// Token: 0x04000807 RID: 2055
	public static L_DllLoader<IBarcodeRead>[] barcodeReadLoaders = new L_DllLoader<IBarcodeRead>[7];
}
