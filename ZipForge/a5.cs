using System;
using ComponentAce.Compression.Libs.zlib;

// Token: 0x0200006C RID: 108
internal class a5 : bm
{
	// Token: 0x06000479 RID: 1145 RVA: 0x00019A34 File Offset: 0x00018A34
	public override void a(j A_0, byte A_1)
	{
		this.a = true;
		if (A_0 == j.a)
		{
			a5.d.next_out = null;
			a5.d.avail_out = 0;
			a5.d.total_out = 0L;
			try
			{
				if (a5.d.r == null)
				{
					a5.d.deflateInit((int)A_1);
				}
				else if (a5.d.r.b0 != (int)A_1)
				{
					a5.d.deflateEnd();
					a5.d.deflateInit((int)A_1);
				}
				else
				{
					a5.d.r.a(a5.d);
				}
			}
			catch
			{
				a5.d.deflateEnd();
				throw;
			}
			this.b = j.a;
		}
		else
		{
			a5.d.next_out = null;
			a5.d.avail_out = 0;
			a5.d.total_out = 0L;
			a5.d.inflateInit();
			this.b = j.b;
		}
		this.c = A_1;
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00019B30 File Offset: 0x00018B30
	public override bool a(uint A_0, long A_1, bool A_2, byte[] A_3, ref long A_4, ref byte[] A_5)
	{
		if (!this.a || this.b != j.a)
		{
			throw b2.a(41);
		}
		int avail_out = (int)A_1 + (int)(A_1 / 10L) + 12 + 255 & -256;
		a5.d.next_in = A_3;
		a5.d.avail_in = (int)A_1;
		a5.d.next_out = A_5;
		a5.d.avail_out = avail_out;
		a5.d.next_in_index = 0;
		a5.d.next_out_index = 0;
		long total_out = a5.d.total_out;
		if (A_1 != (long)((ulong)A_0))
		{
			if (a5.d.deflate(4) < 0)
			{
				return false;
			}
		}
		else if (a5.d.deflate(2) < 0)
		{
			return false;
		}
		if (A_4 == 0L)
		{
			Array.Copy(A_5, 2, A_5, 0, A_5.Length - 2);
			A_4 = a5.d.total_out - total_out - 2L;
		}
		else
		{
			A_4 = a5.d.total_out - total_out;
		}
		if (A_2 && this.c > 0)
		{
			A_4 -= 4L;
		}
		return true;
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00019C3C File Offset: 0x00018C3C
	public override bool a(int A_0, bool A_1, byte[] A_2, out long A_3)
	{
		if (!this.a || this.b != j.b)
		{
			throw b2.a(41);
		}
		A_3 = 0L;
		if (A_0 <= 0)
		{
			return false;
		}
		a5.d.next_in = A_2;
		a5.d.avail_in = A_0;
		int num = 1048576;
		byte[] next_out = new byte[num];
		a5.d.next_out = next_out;
		a5.d.avail_out = num;
		if (a5.d.total_in == 0L)
		{
			Array.Copy(A_2, 0, A_2, 2, A_0);
			ushort value = (ushort)this.a(1);
			byte[] bytes = BitConverter.GetBytes(value);
			Array.Copy(bytes, 0, A_2, 0, 2);
			a5.d.avail_in = A_0 + 2;
		}
		try
		{
			a5.d.next_in_index = 0;
			a5.d.next_out_index = 0;
			for (;;)
			{
				int num2 = a5.d.inflate(0);
				if (num2 < 0 && num2 != -5)
				{
					break;
				}
				if (num2 == -5)
				{
					goto Block_7;
				}
				A_3 += (long)(a5.d.next_out.Length - a5.d.avail_out);
				bool flag;
				base.a(a5.d.next_out, a5.d.next_out.Length - a5.d.avail_out, out flag);
				if (flag)
				{
					goto Block_8;
				}
				if (a5.d.avail_in == 0 && a5.d.avail_out > 0)
				{
					goto IL_16F;
				}
				a5.d.next_out_index = 0;
				a5.d.avail_out = a5.d.next_out.Length;
			}
			return false;
			Block_7:
			return true;
			Block_8:
			return false;
			IL_16F:;
		}
		catch
		{
			a5.d.inflateEnd();
			throw;
		}
		return true;
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00019DDC File Offset: 0x00018DDC
	public override void a()
	{
		if (this.b == j.b)
		{
			a5.d.inflateEnd();
		}
		this.a = false;
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00019DFC File Offset: 0x00018DFC
	private new int a(long A_0, long A_1, long A_2)
	{
		double num = 1.0 / Math.Log(2.0);
		long num2 = (long)Math.Pow(2.0, Math.Round(Math.Log((double)((1L + A_1 / A_0) * (A_2 + A_2 / 2L + 12L + 255L) & -256L)) * num));
		return (int)num2;
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x00019E64 File Offset: 0x00018E64
	private new int a(int A_0)
	{
		switch (A_0)
		{
		case 0:
		case 7:
		case 8:
		case 9:
			return 55928;
		case 1:
		case 2:
			return 376;
		case 3:
		case 4:
			return 24184;
		case 5:
		case 6:
			return 40056;
		default:
			return 0;
		}
	}

	// Token: 0x0400036D RID: 877
	private new bool a;

	// Token: 0x0400036E RID: 878
	private j b;

	// Token: 0x0400036F RID: 879
	private byte c;

	// Token: 0x04000370 RID: 880
	private static ZStream d = new ZStream();
}
