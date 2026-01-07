using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using Aspose.Words.NS013;
using Aspose.Words.NS027;
using Aspose.Words.NS038;
using Aspose.Words.NS068;
using Aspose.Words.NS075;
using Aspose.Words.Rendering;

namespace Aspose.Words.NS070
{
	// Token: 0x02000599 RID: 1433
	internal class c000613
	{
		// Token: 0x0600376C RID: 14188 RVA: 0x0012B238 File Offset: 0x00129438
		internal c000613(c0001de layoutDocument, c0000ba layoutOptions)
		{
			if (layoutDocument == null)
			{
				throw new ArgumentNullException("layoutDocument");
			}
			if (layoutOptions == null)
			{
				throw new ArgumentNullException("layoutOptions");
			}
			this.f001b6a = layoutDocument;
			this.f001a99 = layoutOptions;
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x0012B26C File Offset: 0x0012946C
		static c000613()
		{
			c0001b7.m0005ff(new object[]
			{
				enum00014d.f0006cb,
				TiffCompression.Ccitt3,
				enum00014d.f0006cc,
				TiffCompression.Ccitt4,
				enum00014d.f0006ca,
				TiffCompression.Lzw,
				enum00014d.f0006c9,
				TiffCompression.Rle,
				enum00014d.f0000e3,
				TiffCompression.None
			}, c000613.f001b6c, c000613.f001b6d);
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x0012B300 File Offset: 0x00129500
		internal void m0010ff(int p0, int p1, Stream p2, ImageFormat p3, ImageOptions p4)
		{
			if (p1 < 1)
			{
				throw new ArgumentOutOfRangeException("pageCount");
			}
			if (p3 == null)
			{
				throw new ArgumentNullException("imageFormat");
			}
			this.f001b6b = ((p4 != null) ? p4 : ImageOptions.p000330);
			if (p1 <= 1)
			{
				this.m001101(p0, p2, p3);
				return;
			}
			if (p3.Equals(ImageFormat.Tiff))
			{
				this.m001100(p0, p1, p2);
				return;
			}
			throw new InvalidOperationException("Multiple pages can only be saved to a TIFF image.");
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x0012B370 File Offset: 0x00129570
		private void m001100(int p0, int p1, Stream p2)
		{
			this.m001105(p0, p1);
			if (p1 < 2)
			{
				throw new ArgumentOutOfRangeException("pageCount");
			}
			if (p2 == null)
			{
				throw new ArgumentNullException("stream");
			}
			int num = p0 + p1;
			using (Bitmap bitmap = this.m001102(p0++))
			{
				c00014c c00014c = c00014b.m0003e4(bitmap, p2, c000613.m001104(this.f001b6b.TiffCompression), true);
				while (p0 < num)
				{
					using (Bitmap bitmap2 = this.m001102(p0++))
					{
						c00014b.m0003e5(bitmap2, c00014c);
					}
				}
				c00014b.m0003e6(c00014c);
			}
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x0012B420 File Offset: 0x00129620
		private void m001101(int p0, Stream p1, ImageFormat p2)
		{
			this.m001105(p0, 1);
			if (p1 == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (p2 == null)
			{
				throw new ArgumentNullException("imageFormat");
			}
			if (p2.Equals(ImageFormat.Wmf))
			{
				throw new ArgumentException("Cannot save to WMF. If you want to save to a metafile, specify EMF.", "imageFormat");
			}
			if (p2.Equals(ImageFormat.Emf))
			{
				this.m001103(p0, p1);
				return;
			}
			using (Bitmap bitmap = this.m001102(p0))
			{
				if (p2.Equals(ImageFormat.Tiff))
				{
					c00014b.m0003e4(bitmap, p1, c000613.m001104(this.f001b6b.TiffCompression), false);
				}
				else if (p2.Equals(ImageFormat.Jpeg))
				{
					c00014b.m0003e3(bitmap, p1, this.f001b6b.JpegQuality);
				}
				else
				{
					bitmap.Save(p1, p2);
				}
			}
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x0012B4FC File Offset: 0x001296FC
		private Bitmap m001102(int p0)
		{
			c0002d1 c0002d = this.f001b6a.get_p000013(p0);
			PageInfo pageInfo = new PageInfo(c0002d);
			Size sizeInPixels = pageInfo.GetSizeInPixels(1f, this.f001b6b.Resolution);
			Bitmap bitmap = new Bitmap(sizeInPixels.Width, sizeInPixels.Height, this.f001b6b.p00032e);
			bitmap.SetResolution(this.f001b6b.Resolution, this.f001b6b.Resolution);
			c000612 c = new c000612();
			c0005ee p = c.m000931(c0002d, this.f001a99);
			this.m000931(p, bitmap);
			return bitmap;
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x0012B590 File Offset: 0x00129790
		private void m001103(int p0, Stream p1)
		{
			if (p1 == null)
			{
				throw new ArgumentNullException("stream");
			}
			Bitmap bitmap = null;
			Graphics graphics = null;
			IntPtr intPtr = IntPtr.Zero;
			Metafile metafile = null;
			try
			{
				c0002d1 p2 = this.f001b6a.get_p000013(p0);
				c000612 c = new c000612();
				c0005ee c0005ee = c.m000931(p2, this.f001a99);
				bitmap = c0001c1.m000633(1, 1);
				graphics = Graphics.FromImage(bitmap);
				intPtr = graphics.GetHdc();
				metafile = new Metafile(p1, intPtr, new RectangleF(0f, 0f, (float)c0005ee.p000487, (float)c0005ee.p000488), MetafileFrameUnit.Pixel, this.f001b6b.p00032f);
				this.m000931(c0005ee, metafile);
			}
			finally
			{
				if (metafile != null)
				{
					metafile.Dispose();
				}
				if (intPtr != IntPtr.Zero && graphics != null)
				{
					graphics.ReleaseHdc(intPtr);
				}
				if (graphics != null)
				{
					graphics.Dispose();
				}
				if (bitmap != null)
				{
					bitmap.Dispose();
				}
			}
		}

		// Token: 0x06003773 RID: 14195 RVA: 0x0012B674 File Offset: 0x00129874
		private void m000931(c0005ee p0, Image p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("page");
			}
			if (p1 == null)
			{
				throw new ArgumentNullException("image");
			}
			using (Graphics graphics = Graphics.FromImage(p1))
			{
				graphics.PageUnit = GraphicsUnit.Point;
				graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
				graphics.FillRectangle(new SolidBrush(this.f001b6b.PaperColor), new RectangleF(0f, 0f, p0.p0000e9, p0.p0000b3));
				c000692 c = new c000692();
				c.m000931(p0, graphics);
			}
		}

		// Token: 0x06003774 RID: 14196 RVA: 0x0012B710 File Offset: 0x00129910
		private static enum00014d m001104(TiffCompression p0)
		{
			return (enum00014d)c0001b7.m000600(c000613.f001b6d, p0);
		}

		// Token: 0x06003775 RID: 14197 RVA: 0x0012B728 File Offset: 0x00129928
		private void m001105(int p0, int p1)
		{
			if (p0 < 0 || p0 > this.p000435 - 1)
			{
				throw new ArgumentOutOfRangeException("pageIndex");
			}
			if (p1 < 1 || p0 + p1 > this.p000435)
			{
				throw new ArgumentOutOfRangeException("pageCount");
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06003776 RID: 14198 RVA: 0x0012B760 File Offset: 0x00129960
		internal int p000435
		{
			get
			{
				return this.f001b6a.p000006;
			}
		}

		// Token: 0x04002818 RID: 10264
		private readonly c0001de f001b6a;

		// Token: 0x04002819 RID: 10265
		private readonly c0000ba f001a99;

		// Token: 0x0400281A RID: 10266
		private ImageOptions f001b6b;

		// Token: 0x0400281B RID: 10267
		private static readonly Hashtable f001b6c = new Hashtable();

		// Token: 0x0400281C RID: 10268
		private static readonly Hashtable f001b6d = new Hashtable();
	}
}
