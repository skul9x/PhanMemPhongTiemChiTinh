using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005BF RID: 1471
	internal class c00063b : c000633
	{
		// Token: 0x0600390B RID: 14603 RVA: 0x0013293C File Offset: 0x00130B3C
		internal c00063b(Stream outputStream) : base(outputStream)
		{
		}

		// Token: 0x0600390C RID: 14604 RVA: 0x00132948 File Offset: 0x00130B48
		public override void Write(byte[] srcBuffer, int srcOffset, int srcCount)
		{
			byte[] array = new byte[128];
			byte b = 0;
			byte b2 = 0;
			byte b3 = 0;
			c00063b.enum00063c enum00063c = c00063b.enum00063c.f001c0b;
			for (int i = 0; i < srcCount; i++)
			{
				int num = srcOffset + i;
				if (enum00063c != c00063b.enum00063c.f001c0b)
				{
					b2 = srcBuffer[num];
					b3 = srcBuffer[num - 1];
				}
				switch (enum00063c)
				{
				case c00063b.enum00063c.f001c0b:
					enum00063c = c00063b.enum00063c.f001c0c;
					b = 0;
					break;
				case c00063b.enum00063c.f001c0c:
					if (b2 == b3)
					{
						enum00063c = c00063b.enum00063c.f001c0e;
						b = 2;
					}
					else
					{
						enum00063c = c00063b.enum00063c.f001c0d;
						array[0] = b3;
						b = 1;
					}
					break;
				case c00063b.enum00063c.f001c0d:
					if (b2 == b3)
					{
						this.m001180(array, (int)b);
						enum00063c = c00063b.enum00063c.f001c0e;
						b = 2;
					}
					else
					{
						array[(int)b] = b3;
						b += 1;
						if (b == 128)
						{
							this.m001180(array, (int)b);
							enum00063c = c00063b.enum00063c.f001c0c;
							b = 0;
						}
					}
					break;
				case c00063b.enum00063c.f001c0e:
					if (b2 != b3)
					{
						this.m001181(b3, (int)b);
						enum00063c = c00063b.enum00063c.f001c0c;
						b = 0;
					}
					else
					{
						b += 1;
						if (b == 128)
						{
							this.m001181(b2, (int)b);
							enum00063c = c00063b.enum00063c.f001c0b;
						}
					}
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unknown RLE state."));
				}
			}
			switch (enum00063c)
			{
			case c00063b.enum00063c.f001c0c:
			case c00063b.enum00063c.f001c0d:
				array[(int)b] = b2;
				b += 1;
				this.m001180(array, (int)b);
				break;
			case c00063b.enum00063c.f001c0e:
				this.m001181(b2, (int)b);
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown RLE state."));
			}
			this.f001bdf.WriteByte(128);
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x00132AA8 File Offset: 0x00130CA8
		private void m001180(byte[] p0, int p1)
		{
			this.f001bdf.WriteByte((byte)(p1 - 1));
			this.f001bdf.Write(p0, 0, p1);
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x00132AC8 File Offset: 0x00130CC8
		private void m001181(byte p0, int p1)
		{
			this.f001bdf.WriteByte((byte)(257 - p1));
			this.f001bdf.WriteByte(p0);
		}

		// Token: 0x040028DC RID: 10460
		private const byte f001c0a = 128;

		// Token: 0x040028DD RID: 10461
		private const byte f001bfa = 128;

		// Token: 0x020005C0 RID: 1472
		private enum enum00063c
		{
			// Token: 0x040028DF RID: 10463
			f001c0b,
			// Token: 0x040028E0 RID: 10464
			f001c0c,
			// Token: 0x040028E1 RID: 10465
			f001c0d,
			// Token: 0x040028E2 RID: 10466
			f001c0e
		}
	}
}
