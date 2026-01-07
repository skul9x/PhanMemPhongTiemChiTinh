using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D8 RID: 1496
	internal class c000658 : c000659
	{
		// Token: 0x060039DF RID: 14815 RVA: 0x00135D60 File Offset: 0x00133F60
		internal c000658(byte[] imageBytes)
		{
			this.f000174 = imageBytes;
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x00135D70 File Offset: 0x00133F70
		public override int GetHashCode()
		{
			return this.f000174.GetHashCode();
		}

		// Token: 0x060039E1 RID: 14817 RVA: 0x00135D80 File Offset: 0x00133F80
		internal override c00065a m0011bb()
		{
			c00065a c00065a = new c00065a();
			Bitmap bitmap = null;
			BitmapData bitmapData = null;
			try
			{
				bitmap = (Bitmap)Image.FromStream(new MemoryStream(this.f000174));
				this.f001f7c = bitmap.Palette.Flags;
				this.f001604 = c000658.m0013e7(bitmap.PixelFormat);
				c00065a.f000a46 = bitmap.Width;
				c00065a.f000c1c = bitmap.Height;
				c00065a.f001c84 = c000658.m0013e8(this.f001604);
				c00065a.f001c85 = (this.p00069f ? c000627.p0004ff : c000627.p0004fd);
				bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, this.f001604);
				if (!this.p00069f)
				{
					this.m0013e9(bitmapData, c00065a);
				}
				else
				{
					this.m0013ea(bitmapData, bitmap.Palette.Entries, c00065a);
				}
			}
			finally
			{
				if (bitmapData != null)
				{
					bitmap.UnlockBits(bitmapData);
				}
				if (bitmap != null)
				{
					bitmap.Dispose();
				}
			}
			return c00065a;
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x060039E2 RID: 14818 RVA: 0x00135E80 File Offset: 0x00134080
		internal override byte[] p00003d
		{
			get
			{
				return this.f000174;
			}
		}

		// Token: 0x060039E3 RID: 14819 RVA: 0x00135E88 File Offset: 0x00134088
		private static PixelFormat m0013e7(PixelFormat p0)
		{
			if (p0 > PixelFormat.Format8bppIndexed)
			{
				if (p0 <= PixelFormat.Format16bppGrayScale)
				{
					if (p0 != PixelFormat.Format16bppArgb1555)
					{
						if (p0 == PixelFormat.Format32bppPArgb)
						{
							return p0;
						}
						if (p0 != PixelFormat.Format16bppGrayScale)
						{
							goto IL_C3;
						}
						return PixelFormat.Format24bppRgb;
					}
				}
				else if (p0 <= PixelFormat.Format64bppPArgb)
				{
					if (p0 == PixelFormat.Format48bppRgb)
					{
						return PixelFormat.Format24bppRgb;
					}
					if (p0 != PixelFormat.Format64bppPArgb)
					{
						goto IL_C3;
					}
				}
				else
				{
					if (p0 == PixelFormat.Format32bppArgb)
					{
						return p0;
					}
					if (p0 != PixelFormat.Format64bppArgb)
					{
						goto IL_C3;
					}
				}
				return PixelFormat.Format32bppArgb;
			}
			if (p0 <= PixelFormat.Format32bppRgb)
			{
				switch (p0)
				{
				case PixelFormat.Format16bppRgb555:
				case PixelFormat.Format16bppRgb565:
					break;
				default:
					if (p0 != PixelFormat.Format24bppRgb && p0 != PixelFormat.Format32bppRgb)
					{
						goto IL_C3;
					}
					return p0;
				}
			}
			else
			{
				if (p0 != PixelFormat.Format1bppIndexed && p0 != PixelFormat.Format4bppIndexed && p0 != PixelFormat.Format8bppIndexed)
				{
					goto IL_C3;
				}
				return p0;
			}
			return PixelFormat.Format24bppRgb;
			IL_C3:
			throw new InvalidOperationException(string.Intern("Unexpected pixel format."));
		}

		// Token: 0x060039E4 RID: 14820 RVA: 0x00135F6C File Offset: 0x0013416C
		private static int m0013e8(PixelFormat p0)
		{
			if (p0 > PixelFormat.Format8bppIndexed)
			{
				if (p0 <= PixelFormat.Format48bppRgb)
				{
					if (p0 == PixelFormat.Format32bppPArgb)
					{
						return 8;
					}
					if (p0 != PixelFormat.Format48bppRgb)
					{
						goto IL_7E;
					}
				}
				else if (p0 != PixelFormat.Format64bppPArgb)
				{
					if (p0 == PixelFormat.Format32bppArgb)
					{
						return 8;
					}
					if (p0 != PixelFormat.Format64bppArgb)
					{
						goto IL_7E;
					}
				}
				return 16;
			}
			if (p0 <= PixelFormat.Format32bppRgb)
			{
				if (p0 != PixelFormat.Format24bppRgb && p0 != PixelFormat.Format32bppRgb)
				{
					goto IL_7E;
				}
			}
			else
			{
				if (p0 == PixelFormat.Format1bppIndexed)
				{
					return 1;
				}
				if (p0 == PixelFormat.Format4bppIndexed)
				{
					return 4;
				}
				if (p0 != PixelFormat.Format8bppIndexed)
				{
					goto IL_7E;
				}
			}
			return 8;
			IL_7E:
			throw new InvalidOperationException(string.Intern("Unexpected pixel format."));
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x00136008 File Offset: 0x00134208
		private void m0013e9(BitmapData p0, c00065a p1)
		{
			if (p0.Stride < 0)
			{
				throw new NotSupportedException("A bitmap has a negative stride and this is not yet supported.");
			}
			bool p00069e = this.p00069e;
			int num = p0.Width * 3;
			p1.f001c87 = new byte[num * p0.Height];
			p1.f001c88 = new byte[p00069e ? (p0.Width * p0.Height) : 0];
			p1.f0013ee = new Color[0];
			int num2 = 0;
			int num3 = 0;
			byte[] array = new byte[p0.Stride];
			long num4 = p0.Scan0.ToInt64();
			bool flag = this.f001604 == PixelFormat.Format32bppRgb;
			for (int i = 0; i < p0.Height; i++)
			{
				Marshal.Copy(new IntPtr(num4), array, 0, array.Length);
				int num5 = 0;
				for (int j = 0; j < p0.Width; j++)
				{
					p1.f001c87[num2 + 2] = array[num5++];
					p1.f001c87[num2 + 1] = array[num5++];
					p1.f001c87[num2] = array[num5++];
					num2 += 3;
					if (p00069e)
					{
						byte b = array[num5++];
						if (b < 255)
						{
							p1.f001c86 = true;
						}
						p1.f001c88[num3++] = b;
					}
					else if (flag)
					{
						num5++;
					}
				}
				num4 += (long)p0.Stride;
			}
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x00136178 File Offset: 0x00134378
		private void m0013ea(BitmapData p0, Color[] p1, c00065a p2)
		{
			if (p0.Stride < 0)
			{
				throw new NotSupportedException("A bitmap has a negative stride and this is not yet supported.");
			}
			int num = (int)Math.Ceiling((double)((float)p0.Width * (float)p2.f001c84 / 8f));
			p2.f001c87 = new byte[num * p0.Height];
			p2.f001c88 = new byte[this.p00069e ? (p0.Width * p0.Height) : 0];
			p2.f0013ee = p1;
			int num2 = 0;
			int num3 = 0;
			byte[] array = new byte[p0.Stride];
			long num4 = p0.Scan0.ToInt64();
			if (!this.p00069e)
			{
				for (int i = 0; i < p0.Height; i++)
				{
					Marshal.Copy(new IntPtr(num4), array, 0, array.Length);
					for (int j = 0; j < num; j++)
					{
						p2.f001c87[num2++] = array[j];
					}
					num4 += (long)p0.Stride;
				}
				return;
			}
			int num5 = (1 << p2.f001c84) - 1;
			for (int k = 0; k < p0.Height; k++)
			{
				Marshal.Copy(new IntPtr(num4), array, 0, array.Length);
				for (int l = 0; l < num; l++)
				{
					p2.f001c87[num2] = array[l];
					for (int m = 8 - p2.f001c84; m > 0; m -= p2.f001c84)
					{
						int num6 = p2.f001c87[num2] >> m & num5;
						Color color = p2.f0013ee[num6];
						p2.f001c88[num3++] = color.A;
						if (color.A < 255)
						{
							p2.f001c86 = true;
						}
					}
					num2++;
				}
				num4 += (long)p0.Stride;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x060039E7 RID: 14823 RVA: 0x00136348 File Offset: 0x00134548
		private bool p00069e
		{
			get
			{
				return Image.IsAlphaPixelFormat(this.f001604) || (this.p00069f && (this.f001f7c & 1) == 1);
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x060039E8 RID: 14824 RVA: 0x00136370 File Offset: 0x00134570
		private bool p00069f
		{
			get
			{
				return (this.f001604 & PixelFormat.Indexed) == PixelFormat.Indexed;
			}
		}

		// Token: 0x04002965 RID: 10597
		private const int f001f79 = 1;

		// Token: 0x04002966 RID: 10598
		private const int f001f7a = 2;

		// Token: 0x04002967 RID: 10599
		private const int f001f7b = 4;

		// Token: 0x04002968 RID: 10600
		private readonly byte[] f000174;

		// Token: 0x04002969 RID: 10601
		private int f001f7c;

		// Token: 0x0400296A RID: 10602
		private PixelFormat f001604;
	}
}
