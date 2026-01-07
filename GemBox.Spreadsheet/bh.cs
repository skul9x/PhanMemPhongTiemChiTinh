using System;
using System.IO;

// Token: 0x02000004 RID: 4
internal class bh : Stream
{
	// Token: 0x0600000C RID: 12 RVA: 0x00004AB2 File Offset: 0x00003AB2
	public long f()
	{
		return this.b.a();
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00004ABF File Offset: 0x00003ABF
	public bh(Stream A_0)
	{
		this.a = A_0;
		this.b = new c5();
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00004AD9 File Offset: 0x00003AD9
	public bh(Stream A_0, long A_1)
	{
		this.a = A_0;
		this.b = new c5();
		this.c = A_1;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00004AFA File Offset: 0x00003AFA
	public int d()
	{
		return this.b.b();
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00004B08 File Offset: 0x00003B08
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		int count = A_2;
		if (this.c != 0L)
		{
			if (this.b.a() >= this.c)
			{
				return 0;
			}
			long num = this.c - this.b.a();
			if (num < (long)A_2)
			{
				count = (int)num;
			}
		}
		int num2 = this.a.Read(A_0, A_1, count);
		if (num2 > 0)
		{
			this.b.a(A_0, A_1, num2);
		}
		return num2;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00004B73 File Offset: 0x00003B73
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		if (A_2 > 0)
		{
			this.b.a(A_0, A_1, A_2);
		}
		this.a.Write(A_0, A_1, A_2);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00004B95 File Offset: 0x00003B95
	public virtual bool h()
	{
		return this.a.CanRead;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00004BA2 File Offset: 0x00003BA2
	public virtual bool c()
	{
		return this.a.CanSeek;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00004BAF File Offset: 0x00003BAF
	public virtual bool b()
	{
		return this.a.CanWrite;
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00004BBC File Offset: 0x00003BBC
	public virtual void e()
	{
		this.a.Flush();
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00004BC9 File Offset: 0x00003BC9
	public virtual long g()
	{
		if (this.c == 0L)
		{
			throw new NotImplementedException();
		}
		return this.c;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00004BE1 File Offset: 0x00003BE1
	public virtual long a()
	{
		return this.b.a();
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00004BEE File Offset: 0x00003BEE
	public virtual void b(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00004BF5 File Offset: 0x00003BF5
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00004BFC File Offset: 0x00003BFC
	public virtual void a(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04000007 RID: 7
	private Stream a;

	// Token: 0x04000008 RID: 8
	private c5 b;

	// Token: 0x04000009 RID: 9
	private long c;
}
