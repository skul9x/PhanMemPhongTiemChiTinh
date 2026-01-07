using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Words.NS038;

namespace Aspose.Words.NS016
{
	// Token: 0x02000253 RID: 595
	internal class c00014e
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x00051734 File Offset: 0x0004F934
		internal c00014e(byte[] imageBytes, c000202 imageSize, double cropLeftCoeff, double cropRightCoeff, double cropTopCoeff, double cropBottomCoeff, PointF newResolution, int newWidth, int newHeight, Color initialFill)
		{
			this.f000174 = imageBytes;
			this.f0006cd = imageSize;
			this.f0006ce = cropLeftCoeff;
			this.f0006cf = cropRightCoeff;
			this.f0006d0 = cropTopCoeff;
			this.f0006d1 = cropBottomCoeff;
			this.f0006d2 = newResolution;
			this.f0006d3 = newWidth;
			this.f0006d4 = newHeight;
			this.f0006d5 = initialFill;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00051794 File Offset: 0x0004F994
		internal Image m0003eb()
		{
			return c00014e.m0003eb(this.f000174, this.f0006cd, this.f0006ce, this.f0006cf, this.f0006d0, this.f0006d1, this.f0006d2, this.f0006d3, this.f0006d4, this.f0006d5);
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x000517E4 File Offset: 0x0004F9E4
		internal static Image m0003eb(byte[] p0, c000202 p1, double p2, double p3, double p4, double p5, PointF p6, int p7, int p8, Color p9)
		{
			Image result;
			using (Image image = Image.FromStream(new MemoryStream(p0)))
			{
				GraphicsUnit graphicsUnit = GraphicsUnit.Pixel;
				RectangleF bounds = image.GetBounds(ref graphicsUnit);
				double num = (double)bounds.Left;
				double num2 = (double)bounds.Top;
				double num3 = (double)bounds.Width;
				double num4 = (double)bounds.Height;
				double num5 = num + num3 * Math.Max(0.0, p2);
				double num6 = num + num3 * (1.0 - Math.Max(0.0, p3));
				double num7 = num2 + num4 * Math.Max(0.0, p4);
				double num8 = num2 + num4 * (1.0 - Math.Max(0.0, p5));
				double num9 = (double)p7;
				double num10 = (double)p8;
				double num11 = 1.0 / (1.0 - Math.Min(0.0, p2 + p3));
				double num12 = 1.0 / (1.0 - Math.Min(0.0, p4 + p5));
				double num13 = -Math.Min(0.0, p2);
				double num14 = -Math.Min(0.0, p3);
				double num15 = -Math.Min(0.0, p4);
				double num16 = -Math.Min(0.0, p5);
				double num17 = num9 * num13 * num11;
				double num18 = num9 * (1.0 - num14 * num11);
				double num19 = num10 * num15 * num12;
				double num20 = num10 * (1.0 - num16 * num12);
				RectangleF srcRect = new RectangleF((float)num5, (float)num7, (float)(num6 - num5), (float)(num8 - num7));
				RectangleF destRect = new RectangleF((float)num17, (float)num19, (float)(num18 - num17), (float)(num20 - num19));
				Bitmap bitmap = c0001c1.m000633(p7, p8);
				if (p6.X != 0f && p6.Y != 0f)
				{
					bitmap.SetResolution(p6.X, p6.Y);
				}
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					if (!p9.IsEmpty)
					{
						graphics.Clear(p9);
					}
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					graphics.DrawImage(image, destRect, srcRect, GraphicsUnit.Pixel);
				}
				result = bitmap;
			}
			return result;
		}

		// Token: 0x040014C5 RID: 5317
		private readonly byte[] f000174;

		// Token: 0x040014C6 RID: 5318
		private readonly c000202 f0006cd;

		// Token: 0x040014C7 RID: 5319
		private readonly double f0006ce;

		// Token: 0x040014C8 RID: 5320
		private readonly double f0006cf;

		// Token: 0x040014C9 RID: 5321
		private readonly double f0006d0;

		// Token: 0x040014CA RID: 5322
		private readonly double f0006d1;

		// Token: 0x040014CB RID: 5323
		private readonly PointF f0006d2;

		// Token: 0x040014CC RID: 5324
		private readonly int f0006d3;

		// Token: 0x040014CD RID: 5325
		private readonly int f0006d4;

		// Token: 0x040014CE RID: 5326
		private readonly Color f0006d5;
	}
}
