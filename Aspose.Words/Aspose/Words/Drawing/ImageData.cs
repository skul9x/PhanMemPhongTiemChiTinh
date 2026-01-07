using System;
using System.Collections;
using System.Drawing;
using System.IO;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS038;

namespace Aspose.Words.Drawing
{
	// Token: 0x0200002F RID: 47
	public class ImageData : i000274
	{
		// Token: 0x060002DD RID: 733 RVA: 0x000083BC File Offset: 0x000065BC
		internal ImageData(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000083CC File Offset: 0x000065CC
		static ImageData()
		{
			ImageData.f0015b1.Add(BorderType.Top, 4106);
			ImageData.f0015b1.Add(BorderType.Left, 4107);
			ImageData.f0015b1.Add(BorderType.Bottom, 4108);
			ImageData.f0015b1.Add(BorderType.Right, 4109);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000844C File Offset: 0x0000664C
		public void SetImage(Image image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				c0002a0.m000883(image, memoryStream);
				this.SetImage(memoryStream);
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00008498 File Offset: 0x00006698
		public void SetImage(string fileName)
		{
			c0001c3.m000651(fileName, "fileName");
			using (Stream stream = c0001c4.m000676(fileName))
			{
				this.SetImage(stream);
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000084DC File Offset: 0x000066DC
		public void SetImage(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this.SetImage(c0001c3.m000647(stream));
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x000084F8 File Offset: 0x000066F8
		internal void m000bfb(byte[] p0)
		{
			try
			{
				this.SetImage(p0);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00008524 File Offset: 0x00006724
		public void SetImage(byte[] imageBytes)
		{
			if (imageBytes == null)
			{
				throw new ArgumentNullException("imageBytes");
			}
			this.f0015b0 = null;
			switch (c0001c1.m000607(imageBytes))
			{
			case enum0002b8.f000b99:
			case enum0002b8.f000741:
			case enum0002b8.f000b9a:
			case enum0002b8.f000b9c:
			case enum0002b8.f000b9b:
				if (c0001c1.m000616(imageBytes))
				{
					imageBytes = c0001c1.m00062e(imageBytes, c0001c1.m00062a(imageBytes));
				}
				this.m0006a2(4102, imageBytes);
				return;
			}
			using (MemoryStream memoryStream = new MemoryStream(imageBytes))
			{
				using (Bitmap bitmap = (Bitmap)Image.FromStream(memoryStream))
				{
					c000202 c = c0001c1.m00060e(imageBytes);
					if (c.p0000f4 != (double)bitmap.HorizontalResolution || c.p0000f5 != (double)bitmap.VerticalResolution)
					{
						bitmap.SetResolution((float)c.p0000f4, (float)c.p0000f5);
					}
					this.SetImage(bitmap);
				}
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00008628 File Offset: 0x00006828
		public Image ToImage()
		{
			return Image.FromStream(this.ToStream());
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00008638 File Offset: 0x00006838
		public Stream ToStream()
		{
			if (!this.p0002e3)
			{
				return c0001c4.m000676(this.SourceFullName);
			}
			return new MemoryStream(this.ImageBytes);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000865C File Offset: 0x0000685C
		public byte[] ToByteArray()
		{
			if (this.p0002e3)
			{
				return this.ImageBytes;
			}
			byte[] result;
			using (Stream stream = c0001c4.m000676(this.SourceFullName))
			{
				result = c0001c3.m000647(stream);
			}
			return result;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000086A8 File Offset: 0x000068A8
		public void Save(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			using (Stream stream2 = this.ToStream())
			{
				c0001c3.m000646(stream2, stream);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000086F0 File Offset: 0x000068F0
		public void Save(string fileName)
		{
			c0001c3.m000651(fileName, "fileName");
			using (Stream stream = File.Create(fileName))
			{
				this.Save(stream);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00008734 File Offset: 0x00006934
		public byte[] ImageBytes
		{
			get
			{
				return (byte[])this.m0006a1(4102);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00008748 File Offset: 0x00006948
		internal bool p0002e3
		{
			get
			{
				return this.ImageBytes != null && this.ImageBytes.Length > 0;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00008760 File Offset: 0x00006960
		public bool HasImage
		{
			get
			{
				return this.p0002e3 || this.IsLink;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00008774 File Offset: 0x00006974
		public ImageSize ImageSize
		{
			get
			{
				if (this.f0015b0 == null)
				{
					if (this.p0002e3)
					{
						this.f0015b0 = new ImageSize(c0001c1.m00060e(this.ImageBytes));
					}
					else
					{
						this.f0015b0 = new ImageSize(0, 0);
					}
				}
				return this.f0015b0;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000087B4 File Offset: 0x000069B4
		public ImageType ImageType
		{
			get
			{
				return c0002a0.m000882(this.p0002e4);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000087C4 File Offset: 0x000069C4
		internal enum0002b8 p0002e4
		{
			get
			{
				if (this.p0002e3)
				{
					return c0001c1.m000607(this.ImageBytes);
				}
				if (this.IsLink)
				{
					string extension = Path.GetExtension(this.SourceFullName);
					return c0001c1.m00060b(extension.Substring(1));
				}
				return enum0002b8.f00078f;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00008808 File Offset: 0x00006A08
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000881C File Offset: 0x00006A1C
		public string SourceFullName
		{
			get
			{
				return (string)this.m0006a1(4104);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m0006a2(4104, value);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00008838 File Offset: 0x00006A38
		public bool IsLink
		{
			get
			{
				return c0001c3.m00064e(this.SourceFullName);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00008848 File Offset: 0x00006A48
		public bool IsLinkOnly
		{
			get
			{
				return this.IsLink && !this.p0002e3;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00008860 File Offset: 0x00006A60
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00008874 File Offset: 0x00006A74
		public string Title
		{
			get
			{
				return (string)this.m0006a1(4103);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.m0006a2(4103, value);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00008890 File Offset: 0x00006A90
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x000088A0 File Offset: 0x00006AA0
		public double CropTop
		{
			get
			{
				return this.m000bfc(256);
			}
			set
			{
				this.m000bfd(256, value);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x000088B0 File Offset: 0x00006AB0
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x000088C0 File Offset: 0x00006AC0
		public double CropBottom
		{
			get
			{
				return this.m000bfc(257);
			}
			set
			{
				this.m000bfd(257, value);
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000088D0 File Offset: 0x00006AD0
		// (set) Token: 0x060002FA RID: 762 RVA: 0x000088E0 File Offset: 0x00006AE0
		public double CropLeft
		{
			get
			{
				return this.m000bfc(258);
			}
			set
			{
				this.m000bfd(258, value);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060002FB RID: 763 RVA: 0x000088F0 File Offset: 0x00006AF0
		// (set) Token: 0x060002FC RID: 764 RVA: 0x00008900 File Offset: 0x00006B00
		public double CropRight
		{
			get
			{
				return this.m000bfc(259);
			}
			set
			{
				this.m000bfd(259, value);
			}
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00008910 File Offset: 0x00006B10
		private double m000bfc(int p0)
		{
			return c00026e.m000811((int)this.m0006a1(p0));
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00008924 File Offset: 0x00006B24
		private void m000bfd(int p0, double p1)
		{
			if (p1 < -1.0 || p1 > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			this.m0006a2(p0, c00026e.m000812(p1));
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000895C File Offset: 0x00006B5C
		public BorderCollection Borders
		{
			get
			{
				if (this.f0015af == null)
				{
					this.f0015af = new BorderCollection(this, ImageData.f0015b1);
				}
				return this.f0015af;
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000300 RID: 768 RVA: 0x00008980 File Offset: 0x00006B80
		// (set) Token: 0x06000301 RID: 769 RVA: 0x00008994 File Offset: 0x00006B94
		public Color ChromaKey
		{
			get
			{
				return (Color)this.m0006a1(263);
			}
			set
			{
				this.m0006a2(263, value);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000302 RID: 770 RVA: 0x000089A8 File Offset: 0x00006BA8
		// (set) Token: 0x06000303 RID: 771 RVA: 0x000089C4 File Offset: 0x00006BC4
		public double Brightness
		{
			get
			{
				return ImageData.m000bfe(c00026e.m000811((int)this.m0006a1(265)));
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(265, c00026e.m000812(ImageData.m000bff(value)));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00008A04 File Offset: 0x00006C04
		// (set) Token: 0x06000305 RID: 773 RVA: 0x00008A20 File Offset: 0x00006C20
		public double Contrast
		{
			get
			{
				return ImageData.m000c00(c00026e.m000811((int)this.m0006a1(264)));
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(264, c00026e.m000812(ImageData.m000c01(value)));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00008A60 File Offset: 0x00006C60
		// (set) Token: 0x06000307 RID: 775 RVA: 0x00008A74 File Offset: 0x00006C74
		public bool BiLevel
		{
			get
			{
				return (bool)this.m0006a1(318);
			}
			set
			{
				this.m0006a2(318, value);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00008A88 File Offset: 0x00006C88
		// (set) Token: 0x06000309 RID: 777 RVA: 0x00008A9C File Offset: 0x00006C9C
		public bool GrayScale
		{
			get
			{
				return (bool)this.m0006a1(317);
			}
			set
			{
				this.m0006a2(317, value);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00008AB0 File Offset: 0x00006CB0
		internal static double m000bfe(double p0)
		{
			if (p0 < -0.5 || p0 > 0.5)
			{
				throw new ArgumentOutOfRangeException("escherBrightness");
			}
			return p0 + 0.5;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00008AE0 File Offset: 0x00006CE0
		internal static double m000bff(double p0)
		{
			if (p0 < 0.0 || p0 > 1.0)
			{
				throw new ArgumentOutOfRangeException("percent");
			}
			return p0 - 0.5;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00008B10 File Offset: 0x00006D10
		internal static double m000c00(double p0)
		{
			if (p0 < 0.0)
			{
				throw new ArgumentOutOfRangeException("escherContrast");
			}
			if (p0 <= 1.0)
			{
				return p0 / 2.0;
			}
			return (p0 - 0.5) / p0;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00008B50 File Offset: 0x00006D50
		internal static double m000c01(double p0)
		{
			if (p0 < 0.0 || p0 > 1.0)
			{
				throw new ArgumentOutOfRangeException("percent");
			}
			if (p0 <= 0.5)
			{
				return p0 * 2.0;
			}
			if (p0 < 1.0)
			{
				return 0.5 / (1.0 - p0);
			}
			return double.MaxValue;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00008BC4 File Offset: 0x00006DC4
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00008BD4 File Offset: 0x00006DD4
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00008BE4 File Offset: 0x00006DE4
		object i000274.m000818(int p0)
		{
			return this.f000a4c.m000555(p0);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00008BF4 File Offset: 0x00006DF4
		object i000274.m000819(int p0)
		{
			return this.f000a4c.m000556(p0);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00008C04 File Offset: 0x00006E04
		void i000274.m00081a(int p0, object p1)
		{
			this.m0006a2(p0, p1);
		}

		// Token: 0x04000162 RID: 354
		internal const double f0015ab = 0.0;

		// Token: 0x04000163 RID: 355
		internal const double f0015ac = 1.0;

		// Token: 0x04000164 RID: 356
		internal const double f0015ad = -0.5;

		// Token: 0x04000165 RID: 357
		internal const double f0015ae = 0.5;

		// Token: 0x04000166 RID: 358
		private readonly i00019a f000a4c;

		// Token: 0x04000167 RID: 359
		private BorderCollection f0015af;

		// Token: 0x04000168 RID: 360
		private ImageSize f0015b0;

		// Token: 0x04000169 RID: 361
		private static readonly SortedList f0015b1 = new SortedList();
	}
}
