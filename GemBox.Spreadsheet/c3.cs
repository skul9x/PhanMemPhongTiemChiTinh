using System;
using System.IO;

// Token: 0x0200006C RID: 108
internal class c3 : Stream
{
	// Token: 0x060003F4 RID: 1012 RVA: 0x00024533 File Offset: 0x00023533
	public c3(Stream A_0)
	{
		this.a = A_0;
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00024542 File Offset: 0x00023542
	public long d()
	{
		return this.b;
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x0002454A File Offset: 0x0002354A
	public void c(long A_0)
	{
		this.b -= A_0;
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x0002455C File Offset: 0x0002355C
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		int num = this.a.Read(A_0, A_1, A_2);
		this.c += (long)num;
		return num;
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x00024588 File Offset: 0x00023588
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		this.a.Write(A_0, A_1, A_2);
		this.b += (long)A_2;
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x000245A7 File Offset: 0x000235A7
	public virtual bool g()
	{
		return this.a.CanRead;
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x000245B4 File Offset: 0x000235B4
	public virtual bool c()
	{
		return this.a.CanSeek;
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x000245C1 File Offset: 0x000235C1
	public virtual bool b()
	{
		return this.a.CanWrite;
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x000245CE File Offset: 0x000235CE
	public virtual void e()
	{
		this.a.Flush();
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x000245DB File Offset: 0x000235DB
	public virtual long f()
	{
		return this.a.Length;
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x000245E8 File Offset: 0x000235E8
	public virtual long a()
	{
		return this.a.Position;
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x000245F5 File Offset: 0x000235F5
	public virtual void b(long A_0)
	{
		this.a.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x00024605 File Offset: 0x00023605
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		return this.a.Seek(A_0, A_1);
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x00024614 File Offset: 0x00023614
	public virtual void a(long A_0)
	{
		this.a.SetLength(A_0);
	}

	// Token: 0x04000350 RID: 848
	private Stream a;

	// Token: 0x04000351 RID: 849
	private long b;

	// Token: 0x04000352 RID: 850
	private long c;
}
