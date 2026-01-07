using System;
using System.IO;

// Token: 0x0200008D RID: 141
internal class cx : Stream
{
	// Token: 0x060004CB RID: 1227 RVA: 0x00025F74 File Offset: 0x00024F74
	public cx(Stream A_0, d9 A_1, bool A_2) : this(A_0, A_1, am.i, A_2)
	{
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x00025F80 File Offset: 0x00024F80
	public cx(Stream A_0, d9 A_1, am A_2, bool A_3)
	{
		this.a = new b7(A_0, A_1, A_2, true, A_3);
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x00025F99 File Offset: 0x00024F99
	public virtual int b()
	{
		return this.a.e;
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x00025FA6 File Offset: 0x00024FA6
	public virtual void a(int A_0)
	{
		this.a.e = A_0;
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00025FB4 File Offset: 0x00024FB4
	public int f()
	{
		return this.a.g.Length;
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x00025FC3 File Offset: 0x00024FC3
	public void b(int A_0)
	{
		if (A_0 < this.a.c)
		{
			throw new bb("Don't be silly. Use a bigger buffer.");
		}
		this.a.g = new byte[A_0];
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00025FEF File Offset: 0x00024FEF
	public virtual long i()
	{
		return this.a.a.d;
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00026001 File Offset: 0x00025001
	public virtual long d()
	{
		return this.a.a.h;
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x00026013 File Offset: 0x00025013
	public virtual void h()
	{
		this.a.Close();
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x00026020 File Offset: 0x00025020
	public virtual bool k()
	{
		return this.a.j.CanRead;
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x00026032 File Offset: 0x00025032
	public virtual bool e()
	{
		return false;
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x00026035 File Offset: 0x00025035
	public virtual bool c()
	{
		return this.a.j.CanWrite;
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x00026047 File Offset: 0x00025047
	public virtual void j()
	{
		this.a.Flush();
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x00026054 File Offset: 0x00025054
	public virtual long g()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0002605B File Offset: 0x0002505B
	public virtual long a()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x00026062 File Offset: 0x00025062
	public virtual void b(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x00026069 File Offset: 0x00025069
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		return this.a.Read(A_0, A_1, A_2);
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x00026079 File Offset: 0x00025079
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x00026080 File Offset: 0x00025080
	public virtual void a(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x00026087 File Offset: 0x00025087
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		this.a.Write(A_0, A_1, A_2);
	}

	// Token: 0x04000395 RID: 917
	internal b7 a;
}
