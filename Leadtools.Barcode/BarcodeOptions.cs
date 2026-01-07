using System;
using System.Runtime.InteropServices;

namespace Leadtools.Barcode
{
	// Token: 0x0200020D RID: 525
	[Serializable]
	public abstract class BarcodeOptions : ICloneable
	{
		// Token: 0x060003A2 RID: 930
		public abstract BarcodeSymbology[] GetSupportedSymbologies();

		// Token: 0x060003A3 RID: 931 RVA: 0x0000F490 File Offset: 0x0000E890
		[return: MarshalAs(UnmanagedType.U1)]
		public bool IsSupportedSymbology(BarcodeSymbology symbology)
		{
			BarcodeSymbology[] supportedSymbologies = this.GetSupportedSymbologies();
			int num = 0;
			int num2 = supportedSymbologies.Length;
			if (0 < num2)
			{
				while (supportedSymbologies[num] != symbology)
				{
					num++;
					if (num >= num2)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060003A4 RID: 932
		public abstract object Clone();

		// Token: 0x060003A5 RID: 933
		public abstract void CopyTo(BarcodeOptions options);
	}
}
