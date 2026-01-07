using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E3 RID: 483
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct BITMAPFILEHEADER
	{
		// Token: 0x04001151 RID: 4433
		public short bfType;

		// Token: 0x04001152 RID: 4434
		public int bfSize;

		// Token: 0x04001153 RID: 4435
		public short bfReserved1;

		// Token: 0x04001154 RID: 4436
		public short bfReserved2;

		// Token: 0x04001155 RID: 4437
		public int bfOffBits;
	}
}
