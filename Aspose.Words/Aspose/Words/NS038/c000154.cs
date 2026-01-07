using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Aspose.Words.NS038
{
	// Token: 0x02000358 RID: 856
	internal class c000154
	{
		// Token: 0x06001E5B RID: 7771 RVA: 0x000A460C File Offset: 0x000A280C
		private c000154()
		{
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x000A4614 File Offset: 0x000A2814
		public static Bitmap m0003f5(Bitmap p0)
		{
			Bitmap bitmap = new Bitmap(p0.Width, p0.Height, PixelFormat.Format32bppArgb);
			bitmap.SetResolution(p0.HorizontalResolution, p0.VerticalResolution);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.DrawImageUnscaled(p0, 0, 0);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x000A4664 File Offset: 0x000A2864
		public static Bitmap m0003f6(Bitmap p0)
		{
			Bitmap bitmap;
			if (p0.PixelFormat != PixelFormat.Format32bppArgb)
			{
				bitmap = new Bitmap(p0.Width, p0.Height, PixelFormat.Format32bppArgb);
				bitmap.SetResolution(p0.HorizontalResolution, p0.VerticalResolution);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.DrawImageUnscaled(p0, 0, 0);
					goto IL_54;
				}
			}
			bitmap = p0;
			IL_54:
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			int num = bitmapData.Stride * bitmapData.Height;
			byte[] array = new byte[num];
			Marshal.Copy(bitmapData.Scan0, array, 0, num);
			bitmap.UnlockBits(bitmapData);
			Bitmap bitmap2 = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format1bppIndexed);
			BitmapData bitmapData2 = bitmap2.LockBits(new Rectangle(0, 0, bitmap2.Width, bitmap2.Height), ImageLockMode.WriteOnly, PixelFormat.Format1bppIndexed);
			num = bitmapData2.Stride * bitmapData2.Height;
			byte[] array2 = new byte[num];
			int height = bitmap.Height;
			int width = bitmap.Width;
			for (int i = 0; i < height; i++)
			{
				int num2 = i * bitmapData.Stride;
				int num3 = i * bitmapData2.Stride;
				int num4 = 0;
				int num5 = 128;
				for (int j = 0; j < width; j++)
				{
					int num6 = (int)(array[num2 + 1] + array[num2 + 2] + array[num2 + 3]);
					if (num6 > 500)
					{
						num4 += (int)((byte)num5);
					}
					if (num5 == 1)
					{
						array2[num3] = (byte)num4;
						num3++;
						num4 = 0;
						num5 = 128;
					}
					else
					{
						num5 >>= 1;
					}
					num2 += 4;
				}
				if (num5 != 128)
				{
					array2[num3] = (byte)num4;
				}
			}
			Marshal.Copy(array2, 0, bitmapData2.Scan0, num);
			bitmap2.UnlockBits(bitmapData2);
			if (bitmap != p0)
			{
				bitmap.Dispose();
			}
			return bitmap2;
		}
	}
}
