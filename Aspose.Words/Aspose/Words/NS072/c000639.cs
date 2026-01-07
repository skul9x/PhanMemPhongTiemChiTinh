using System;
using System.IO;

namespace Aspose.Words.NS072
{
	// Token: 0x020005BD RID: 1469
	internal class c000639
	{
		// Token: 0x060038FD RID: 14589 RVA: 0x00132400 File Offset: 0x00130600
		public c000639(enum000636 predictor, int colors, int columns, int bpp)
		{
			this.m00117f(colors, bpp);
			this.f000b8f = colors;
			this.f00014f = columns;
			this.f001c08 = bpp;
			this.f001be9 = predictor;
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x00132430 File Offset: 0x00130630
		public MemoryStream m00116f(MemoryStream p0)
		{
			MemoryStream memoryStream = new MemoryStream((int)((double)p0.Length + Math.Round((double)p0.Length / (double)(this.f000b8f * this.f00014f))));
			p0.Position = 0L;
			memoryStream.Position = 0L;
			this.f001c05 = (int)((double)this.f000b8f * Math.Round((double)this.f001c08 / 8.0));
			this.f001c04 = this.f001c05 * this.f00014f;
			this.f001c06 = new byte[this.f001c04];
			this.f001c07 = new byte[this.f001c04];
			for (int i = 0; i < this.f001c05; i++)
			{
				this.f001c07[i] = 0;
			}
			byte[] array = new byte[this.f001c04];
			while (p0.Position < p0.Length)
			{
				for (int j = 0; j < this.f001c04; j++)
				{
					int num = p0.ReadByte();
					if (num == -1)
					{
						break;
					}
					this.f001c06[j] = (byte)num;
				}
				if (this.f001be9 == enum000636.f001bf7)
				{
					this.f001c09 = this.m001178();
				}
				else
				{
					this.f001c09 = this.f001be9;
				}
				for (int k = 0; k < this.f001c04; k++)
				{
					array[k] = this.m001179(this.f001c09, this.f001c06[k], k);
				}
				for (int l = 0; l < this.f001c04; l++)
				{
					this.f001c07[l] = this.f001c06[l];
				}
				memoryStream.WriteByte(this.m001177(this.f001c09));
				memoryStream.Write(array, 0, this.f001c04);
			}
			return memoryStream;
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x001325D4 File Offset: 0x001307D4
		private byte m001177(enum000636 p0)
		{
			byte result;
			switch (p0)
			{
			case enum000636.f001bf2:
				result = 0;
				break;
			case enum000636.f001bf3:
				result = 1;
				break;
			case enum000636.f001bf4:
				result = 2;
				break;
			case enum000636.f001bf5:
				result = 3;
				break;
			case enum000636.f001bf6:
				result = 4;
				break;
			default:
				throw new ArgumentException("Unsupported predictor type");
			}
			return result;
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x00132624 File Offset: 0x00130824
		private enum000636 m001178()
		{
			enum000636 result = enum000636.f001bf0;
			double num = double.PositiveInfinity;
			byte[] array = new byte[this.f001c04];
			for (enum000636 @enum = enum000636.f001bf2; @enum != enum000636.f001bf7; @enum++)
			{
				for (int i = 0; i < this.f001c04; i++)
				{
					array[i] = this.f001c06[i];
				}
				for (int j = 0; j < this.f001c04; j++)
				{
					array[j] = this.m001179(@enum, array[j], j);
				}
				double num2 = 0.0;
				for (int k = 0; k < this.f001c04; k++)
				{
					num2 += (double)array[k];
				}
				num2 /= (double)this.f001c04;
				if (num2 < num)
				{
					result = @enum;
					num = num2;
				}
			}
			return result;
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x001326E8 File Offset: 0x001308E8
		private byte m001179(enum000636 p0, byte p1, int p2)
		{
			byte result;
			if (p0 != enum000636.f001bf0)
			{
				switch (p0)
				{
				case enum000636.f001bf2:
					result = p1;
					break;
				case enum000636.f001bf3:
					result = this.m00117a(p1, p2);
					break;
				case enum000636.f001bf4:
					result = this.m00117b(p1, p2);
					break;
				case enum000636.f001bf5:
					result = this.m00117c(p1, p2);
					break;
				case enum000636.f001bf6:
					result = this.m00117d(p1, p2);
					break;
				default:
					throw new InvalidOperationException("Please report exception.");
				}
			}
			else
			{
				result = this.m00117c(p1, p2);
			}
			return result;
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x00132764 File Offset: 0x00130964
		private byte m00117a(byte p0, int p1)
		{
			int num = (int)((p1 - this.f001c05 >= 0) ? this.f001c06[p1 - this.f001c05] : 0);
			return (byte)(((int)p0 - num) % 256);
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x0013279C File Offset: 0x0013099C
		private byte m00117b(byte p0, int p1)
		{
			int num = (int)this.f001c07[p1];
			return (byte)(((int)p0 - num) % 256);
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x001327BC File Offset: 0x001309BC
		private byte m00117c(byte p0, int p1)
		{
			int num = (int)((p1 - this.f001c05 >= 0) ? this.f001c06[p1 - this.f001c05] : 0);
			num = (num + (int)this.f001c07[p1]) / 2;
			return (byte)(Math.Floor((double)((int)p0 - num)) % 256.0);
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x00132808 File Offset: 0x00130A08
		private byte m00117d(byte p0, int p1)
		{
			byte p2 = (p1 - this.f001c05 >= 0) ? this.f001c06[p1 - this.f001c05] : 0;
			byte p3 = (p1 - this.f001c05 >= 0) ? this.f001c07[p1 - this.f001c05] : 0;
			byte p4 = this.f001c07[p1];
			return (byte)(((int)p0 - this.m00117e(p2, p4, p3)) % 256);
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x0013286C File Offset: 0x00130A6C
		private int m00117e(byte p0, byte p1, byte p2)
		{
			int num = (int)(p0 + p1 - p2);
			int num2 = Math.Abs(num - (int)p0);
			int num3 = Math.Abs(num - (int)p1);
			int num4 = Math.Abs(num - (int)p2);
			int result;
			if (num2 <= num3 && num2 <= num4)
			{
				result = (int)p0;
			}
			else if (num3 <= num4)
			{
				result = (int)p1;
			}
			else
			{
				result = (int)p2;
			}
			return result;
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x001328B8 File Offset: 0x00130AB8
		private void m00117f(int p0, int p1)
		{
			if (p0 > 4 || p0 < 1)
			{
				throw new ArgumentException("Invalid color.");
			}
			switch (p1)
			{
			case 1:
			case 2:
			case 4:
				return;
			case 3:
				break;
			default:
				if (p1 == 8)
				{
					return;
				}
				break;
			}
			throw new ArgumentException("Invalid bpp.");
		}

		// Token: 0x040028D3 RID: 10451
		private int f001c04;

		// Token: 0x040028D4 RID: 10452
		private int f001c05;

		// Token: 0x040028D5 RID: 10453
		private byte[] f001c06;

		// Token: 0x040028D6 RID: 10454
		private byte[] f001c07;

		// Token: 0x040028D7 RID: 10455
		private int f000b8f;

		// Token: 0x040028D8 RID: 10456
		private int f00014f;

		// Token: 0x040028D9 RID: 10457
		private int f001c08;

		// Token: 0x040028DA RID: 10458
		private enum000636 f001be9;

		// Token: 0x040028DB RID: 10459
		private enum000636 f001c09;
	}
}
