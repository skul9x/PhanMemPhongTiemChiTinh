using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace Aspose.Words.Rendering
{
	// Token: 0x02000641 RID: 1601
	public class ImageOptions
	{
		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06003D9A RID: 15770 RVA: 0x00143834 File Offset: 0x00141A34
		// (set) Token: 0x06003D9B RID: 15771 RVA: 0x0014383C File Offset: 0x00141A3C
		public Color PaperColor
		{
			get
			{
				return this.f001603;
			}
			set
			{
				this.f001603 = value;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06003D9C RID: 15772 RVA: 0x00143848 File Offset: 0x00141A48
		// (set) Token: 0x06003D9D RID: 15773 RVA: 0x00143850 File Offset: 0x00141A50
		internal PixelFormat p00032e
		{
			get
			{
				return this.f001604;
			}
			set
			{
				if (value == PixelFormat.Format16bppGrayScale || (value & PixelFormat.Indexed) == PixelFormat.Indexed)
				{
					throw new ArgumentException(string.Intern("Indexed and grayscale formats are not supported."));
				}
				this.f001604 = value;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06003D9E RID: 15774 RVA: 0x00143884 File Offset: 0x00141A84
		// (set) Token: 0x06003D9F RID: 15775 RVA: 0x0014388C File Offset: 0x00141A8C
		public float Resolution
		{
			get
			{
				return this.f001605;
			}
			set
			{
				if (value <= 0f)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f001605 = value;
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06003DA0 RID: 15776 RVA: 0x001438A8 File Offset: 0x00141AA8
		// (set) Token: 0x06003DA1 RID: 15777 RVA: 0x001438B0 File Offset: 0x00141AB0
		public int JpegQuality
		{
			get
			{
				return this.f001606;
			}
			set
			{
				if (value < 0 || value > 100)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f001606 = value;
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06003DA2 RID: 15778 RVA: 0x001438D0 File Offset: 0x00141AD0
		// (set) Token: 0x06003DA3 RID: 15779 RVA: 0x001438D8 File Offset: 0x00141AD8
		public TiffCompression TiffCompression
		{
			get
			{
				return this.f001607;
			}
			set
			{
				this.f001607 = value;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06003DA4 RID: 15780 RVA: 0x001438E4 File Offset: 0x00141AE4
		// (set) Token: 0x06003DA5 RID: 15781 RVA: 0x001438EC File Offset: 0x00141AEC
		internal EmfType p00032f
		{
			get
			{
				return this.f001608;
			}
			set
			{
				this.f001608 = value;
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06003DA6 RID: 15782 RVA: 0x001438F8 File Offset: 0x00141AF8
		internal static ImageOptions p000330
		{
			get
			{
				return ImageOptions.f001609;
			}
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x00143900 File Offset: 0x00141B00
		public ImageOptions Clone()
		{
			return (ImageOptions)base.MemberwiseClone();
		}

		// Token: 0x04002C4A RID: 11338
		private Color f001603 = Color.White;

		// Token: 0x04002C4B RID: 11339
		private PixelFormat f001604 = PixelFormat.Format32bppArgb;

		// Token: 0x04002C4C RID: 11340
		private float f001605 = 96f;

		// Token: 0x04002C4D RID: 11341
		private int f001606 = 50;

		// Token: 0x04002C4E RID: 11342
		private TiffCompression f001607 = TiffCompression.Lzw;

		// Token: 0x04002C4F RID: 11343
		private EmfType f001608 = EmfType.EmfPlusDual;

		// Token: 0x04002C50 RID: 11344
		private static readonly ImageOptions f001609 = new ImageOptions();
	}
}
