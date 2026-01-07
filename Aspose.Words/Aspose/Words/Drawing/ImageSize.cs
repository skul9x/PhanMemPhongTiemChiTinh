using System;
using Aspose.Words.NS013;
using Aspose.Words.NS038;

namespace Aspose.Words.Drawing
{
	// Token: 0x02000030 RID: 48
	public class ImageSize
	{
		// Token: 0x06000313 RID: 787 RVA: 0x00008C10 File Offset: 0x00006E10
		public ImageSize(int widthPixels, int heightPixels) : this(widthPixels, heightPixels, 96.0, 96.0)
		{
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00008C2C File Offset: 0x00006E2C
		public ImageSize(int widthPixels, int heightPixels, double horizontalResolution, double verticalResolution)
		{
			this.f0015b2 = widthPixels;
			this.f0015b3 = heightPixels;
			this.f000ac3 = horizontalResolution;
			this.f000ac4 = verticalResolution;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00008C54 File Offset: 0x00006E54
		internal ImageSize(c000202 core)
		{
			this.f0015b2 = core.p0000e9;
			this.f0015b3 = core.p0000b3;
			this.f000ac3 = core.p0000f4;
			this.f000ac4 = core.p0000f5;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00008C8C File Offset: 0x00006E8C
		internal bool p0002e5
		{
			get
			{
				return this.WidthPixels > 0 && this.HeightPixels > 0;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00008CA4 File Offset: 0x00006EA4
		public int WidthPixels
		{
			get
			{
				return this.f0015b2;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00008CAC File Offset: 0x00006EAC
		public int HeightPixels
		{
			get
			{
				return this.f0015b3;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00008CB4 File Offset: 0x00006EB4
		public double HorizontalResolution
		{
			get
			{
				return this.f000ac3;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00008CBC File Offset: 0x00006EBC
		public double VerticalResolution
		{
			get
			{
				return this.f000ac4;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00008CC4 File Offset: 0x00006EC4
		public double WidthPoints
		{
			get
			{
				return ConvertUtil.PixelToPoint((double)this.f0015b2, this.f000ac3);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00008CD8 File Offset: 0x00006ED8
		public double HeightPoints
		{
			get
			{
				return ConvertUtil.PixelToPoint((double)this.f0015b3, this.f000ac4);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00008CEC File Offset: 0x00006EEC
		internal int p000179
		{
			get
			{
				return c00026e.m0007f9((double)this.f0015b2, this.f000ac3);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00008D00 File Offset: 0x00006F00
		internal int p00017a
		{
			get
			{
				return c00026e.m0007f9((double)this.f0015b3, this.f000ac4);
			}
		}

		// Token: 0x0400016A RID: 362
		private readonly int f0015b2;

		// Token: 0x0400016B RID: 363
		private readonly int f0015b3;

		// Token: 0x0400016C RID: 364
		private readonly double f000ac3;

		// Token: 0x0400016D RID: 365
		private readonly double f000ac4;
	}
}
