using System;
using System.IO;

// Token: 0x0200005F RID: 95
internal class bf
{
	// Token: 0x06000398 RID: 920 RVA: 0x00014A8F File Offset: 0x00013A8F
	public bf(uint A_0, int A_1, int A_2)
	{
		this.e = false;
		this.b = A_0;
		this.c = (long)A_1;
		this.d = (long)A_2;
	}

	// Token: 0x06000399 RID: 921 RVA: 0x00014ABC File Offset: 0x00013ABC
	public bool d()
	{
		return this.e;
	}

	// Token: 0x0600039A RID: 922 RVA: 0x00014AC4 File Offset: 0x00013AC4
	public void a(bool A_0)
	{
		this.e = A_0;
	}

	// Token: 0x0600039B RID: 923 RVA: 0x00014ACD File Offset: 0x00013ACD
	public bf(uint A_0, long A_1, long A_2)
	{
		this.e = true;
		this.b = A_0;
		this.c = A_1;
		this.d = A_2;
	}

	// Token: 0x0600039C RID: 924 RVA: 0x00014AF8 File Offset: 0x00013AF8
	public bf(uint A_0, long A_1, long A_2, bool A_3, bool A_4)
	{
		this.f = A_4;
		this.e = A_3;
		this.b = A_0;
		this.c = A_1;
		this.d = A_2;
	}

	// Token: 0x0600039D RID: 925 RVA: 0x00014B2C File Offset: 0x00013B2C
	public static bf a(Stream A_0, long A_1, bool A_2)
	{
		if (A_1 != 0L)
		{
			A_0.Seek(A_1, SeekOrigin.Current);
		}
		bool a_ = true;
		BinaryReader binaryReader = new BinaryReader(A_0);
		int num = binaryReader.ReadInt32();
		if (num == 134695760)
		{
			num = binaryReader.ReadInt32();
		}
		else
		{
			a_ = false;
		}
		uint a_2 = (uint)num;
		long a_3;
		long a_4;
		if (A_2)
		{
			a_3 = binaryReader.ReadInt64();
			a_4 = binaryReader.ReadInt64();
		}
		else
		{
			a_3 = (long)binaryReader.ReadInt32();
			a_4 = (long)binaryReader.ReadInt32();
		}
		return new bf(a_2, a_3, a_4, A_2, a_);
	}

	// Token: 0x0600039E RID: 926 RVA: 0x00014BA5 File Offset: 0x00013BA5
	public uint e()
	{
		return this.b;
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00014BAD File Offset: 0x00013BAD
	public void a(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00014BB6 File Offset: 0x00013BB6
	public long f()
	{
		return this.c;
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x00014BBE File Offset: 0x00013BBE
	public void a(long A_0)
	{
		if (A_0 > 2147483647L)
		{
			this.e = true;
		}
		this.c = A_0;
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00014BD7 File Offset: 0x00013BD7
	public long g()
	{
		return this.d;
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x00014BDF File Offset: 0x00013BDF
	public void b(long A_0)
	{
		if (A_0 > 2147483647L)
		{
			this.e = true;
		}
		this.d = A_0;
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x00014BF8 File Offset: 0x00013BF8
	public long a()
	{
		return 134695760L;
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x00014C00 File Offset: 0x00013C00
	public void a(Stream A_0, long A_1)
	{
		if (A_1 != 0L)
		{
			A_0.Seek(A_1, SeekOrigin.Current);
		}
		BinaryWriter binaryWriter = new BinaryWriter(A_0);
		binaryWriter.Write(134695760);
		binaryWriter.Write(this.b);
		binaryWriter.Write(this.e ? this.c : ((long)((int)this.c)));
		binaryWriter.Write(this.e ? this.d : ((long)((int)this.d)));
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x00014C78 File Offset: 0x00013C78
	public int b()
	{
		int num = 4;
		if (this.f)
		{
			num += 4;
		}
		if (this.e)
		{
			num += 16;
		}
		else
		{
			num += 8;
		}
		return num;
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x00014CA7 File Offset: 0x00013CA7
	public object c()
	{
		return new bf(this.b, this.c, this.d);
	}

	// Token: 0x040002DC RID: 732
	private const int a = 134695760;

	// Token: 0x040002DD RID: 733
	private uint b;

	// Token: 0x040002DE RID: 734
	private long c;

	// Token: 0x040002DF RID: 735
	private long d;

	// Token: 0x040002E0 RID: 736
	private bool e;

	// Token: 0x040002E1 RID: 737
	private bool f = true;
}
