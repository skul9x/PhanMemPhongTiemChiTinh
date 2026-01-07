using System;
using System.Runtime.InteropServices;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001E2 RID: 482
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct BITMAPINFOHEADER
	{
		// Token: 0x06000A73 RID: 2675 RVA: 0x000272D8 File Offset: 0x000262D8
		public BITMAPINFOHEADER(int size)
		{
			if (size == 0)
			{
			}
			this.biSize = 40;
			this.biWidth = 0;
			this.biHeight = 0;
			this.biPlanes = 0;
			this.biBitCount = 0;
			this.biCompression = 0;
			this.biSizeImage = 0;
			this.biXPelsPerMeter = 0;
			this.biYPelsPerMeter = 0;
			this.biClrUsed = 0;
			this.biClrImportant = 0;
		}

		// Token: 0x04001146 RID: 4422
		public int biSize;

		// Token: 0x04001147 RID: 4423
		public int biWidth;

		// Token: 0x04001148 RID: 4424
		public int biHeight;

		// Token: 0x04001149 RID: 4425
		public short biPlanes;

		// Token: 0x0400114A RID: 4426
		public short biBitCount;

		// Token: 0x0400114B RID: 4427
		public int biCompression;

		// Token: 0x0400114C RID: 4428
		public int biSizeImage;

		// Token: 0x0400114D RID: 4429
		public int biXPelsPerMeter;

		// Token: 0x0400114E RID: 4430
		public int biYPelsPerMeter;

		// Token: 0x0400114F RID: 4431
		public int biClrUsed;

		// Token: 0x04001150 RID: 4432
		public int biClrImportant;
	}
}
