using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005BB RID: 1467
	internal class c000637 : c000633
	{
		// Token: 0x060038ED RID: 14573 RVA: 0x00132084 File Offset: 0x00130284
		public c000637(Stream outputStream) : base(outputStream)
		{
			this.f001bdf = outputStream;
			this.f001bfe = new c000638[5021];
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x001320A4 File Offset: 0x001302A4
		public c000637(Stream outputStream, enum000636 predictor, int colors, int columns, int bpp) : this(outputStream)
		{
			if (predictor != enum000636.f001bf0)
			{
				this.f001c01 = new c000639(predictor, colors, columns, bpp);
				return;
			}
			this.f001c01 = null;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x001320CC File Offset: 0x001302CC
		public override void Write(byte[] srcBuffer, int srcOffset, int srcCount)
		{
			if (this.f001c01 != null)
			{
				this.f001bfd = this.f001c01.m00116f(new MemoryStream(srcBuffer, srcOffset, srcCount));
				this.f001bfd.Position = 0L;
			}
			else
			{
				this.f001bfd = new MemoryStream(srcBuffer, srcOffset, srcCount);
			}
			this.m001171();
			this.m001172();
			this.m001175();
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x0013212C File Offset: 0x0013032C
		private void m001171()
		{
			this.f001bff = 0;
			this.f001c00 = 128;
			this.f000aef = 9;
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x00132148 File Offset: 0x00130348
		private void m001172()
		{
			for (int i = 0; i < this.f001bfe.Length; i++)
			{
				this.f001bfe[i].p0002bb = -1;
			}
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x0013217C File Offset: 0x0013037C
		private void m001173()
		{
			if (this.f001c00 != 128)
			{
				this.f001bdf.WriteByte((byte)this.f001bff);
			}
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x001321A0 File Offset: 0x001303A0
		private void m001174(bool p0)
		{
			if (p0)
			{
				this.f001bff |= (int)this.f001c00;
			}
			this.f001c00 = (byte)(this.f001c00 >> 1);
			if (this.f001c00 == 0)
			{
				this.f001bdf.WriteByte((byte)this.f001bff);
				this.f001bff = 0;
				this.f001c00 = 128;
			}
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x00132200 File Offset: 0x00130400
		private void m000d49(int p0)
		{
			for (int num = 1 << this.f000aef - 1; num != 0; num >>= 1)
			{
				this.m001174((num & p0) != 0);
			}
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x00132234 File Offset: 0x00130434
		private void m001175()
		{
			int num = 258;
			int num2 = this.f001bfd.ReadByte();
			if (num2 == -1)
			{
				num2 = 257;
			}
			this.m000d49(256);
			int num3;
			while ((num3 = this.f001bfd.ReadByte()) != -1)
			{
				int num4 = this.m001176(num2, num3);
				if (num == 1 << this.f000aef)
				{
					if (this.f000aef < 12)
					{
						this.f000aef++;
					}
					else
					{
						num = 258;
						this.m001172();
						this.m000d49(256);
						this.f000aef = 9;
					}
				}
				if (this.f001bfe[num4].p0002bb != -1)
				{
					num2 = this.f001bfe[num4].p0002bb;
				}
				else
				{
					this.f001bfe[num4].p0002bb = num++;
					this.f001bfe[num4].p0001e2 = num2;
					this.f001bfe[num4].p000469 = (byte)num3;
					this.m000d49(num2);
					num2 = num3;
				}
			}
			this.m000d49(num2);
			this.m000d49(257);
			this.m001173();
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x00132354 File Offset: 0x00130554
		private int m001176(int p0, int p1)
		{
			int num = p1 << this.f000aef - 8 ^ p0;
			int num2 = (num == 0) ? 1 : (5021 - num);
			for (;;)
			{
				c000638 c = this.f001bfe[num];
				if (c.p0002bb == -1 || (c.p0001e2 == p0 && c.p000469 == (byte)p1))
				{
					break;
				}
				num -= num2;
				if (num < 0)
				{
					num += 5021;
				}
			}
			return num;
		}

		// Token: 0x040028C5 RID: 10437
		private const int f001bf8 = 5021;

		// Token: 0x040028C6 RID: 10438
		private const int f001bf9 = 256;

		// Token: 0x040028C7 RID: 10439
		private const int f001bfa = 257;

		// Token: 0x040028C8 RID: 10440
		private const int f001bfb = -1;

		// Token: 0x040028C9 RID: 10441
		private const int f001bfc = 12;

		// Token: 0x040028CA RID: 10442
		private MemoryStream f001bfd;

		// Token: 0x040028CB RID: 10443
		private c000638[] f001bfe;

		// Token: 0x040028CC RID: 10444
		private int f001bff;

		// Token: 0x040028CD RID: 10445
		private byte f001c00;

		// Token: 0x040028CE RID: 10446
		private int f000aef;

		// Token: 0x040028CF RID: 10447
		private c000639 f001c01;
	}
}
