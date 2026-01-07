using System;
using System.IO;

// Token: 0x02000003 RID: 3
internal class c5
{
	// Token: 0x06000004 RID: 4 RVA: 0x000048FF File Offset: 0x000038FF
	public long a()
	{
		return this.b;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00004907 File Offset: 0x00003907
	public int b()
	{
		return (int)(~(int)this.d);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00004910 File Offset: 0x00003910
	public int a(Stream A_0)
	{
		return this.a(A_0, null);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000491C File Offset: 0x0000391C
	public int a(Stream A_0, Stream A_1)
	{
		if (A_0 == null)
		{
			throw new ey("bad input.", new ArgumentException("The input stream must not be null.", "input"));
		}
		byte[] array = new byte[8192];
		int count = 8192;
		this.b = 0L;
		int i = A_0.Read(array, 0, count);
		if (A_1 != null)
		{
			A_1.Write(array, 0, i);
		}
		this.b += (long)i;
		while (i > 0)
		{
			this.a(array, 0, i);
			i = A_0.Read(array, 0, count);
			if (A_1 != null)
			{
				A_1.Write(array, 0, i);
			}
			this.b += (long)i;
		}
		return (int)(~(int)this.d);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000049BF File Offset: 0x000039BF
	internal int a(uint A_0, byte A_1)
	{
		return (int)(c5.c[(int)((UIntPtr)((A_0 ^ (uint)A_1) & 255U))] ^ A_0 >> 8);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000049D8 File Offset: 0x000039D8
	public void a(byte[] A_0, int A_1, int A_2)
	{
		if (A_0 == null)
		{
			throw new ey("Bad buffer.", new ArgumentException("The data buffer must not be null.", "block"));
		}
		for (int i = 0; i < A_2; i++)
		{
			int num = A_1 + i;
			this.d = (this.d >> 8 ^ c5.c[(int)((UIntPtr)((uint)A_0[num] ^ (this.d & 255U)))]);
		}
		this.b += (long)A_2;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00004A48 File Offset: 0x00003A48
	static c5()
	{
		uint num = 3988292384U;
		c5.c = new uint[256];
		for (uint num2 = 0U; num2 < 256U; num2 += 1U)
		{
			uint num3 = num2;
			for (uint num4 = 8U; num4 > 0U; num4 -= 1U)
			{
				if ((num3 & 1U) == 1U)
				{
					num3 = (num3 >> 1 ^ num);
				}
				else
				{
					num3 >>= 1;
				}
			}
			c5.c[(int)((UIntPtr)num2)] = num3;
		}
	}

	// Token: 0x04000003 RID: 3
	private const int a = 8192;

	// Token: 0x04000004 RID: 4
	private long b;

	// Token: 0x04000005 RID: 5
	private static uint[] c;

	// Token: 0x04000006 RID: 6
	private uint d = uint.MaxValue;
}
