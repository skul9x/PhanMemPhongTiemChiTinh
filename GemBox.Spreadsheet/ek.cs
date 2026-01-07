using System;
using System.IO;

// Token: 0x0200008C RID: 140
internal class ek : Stream
{
	// Token: 0x060004B9 RID: 1209 RVA: 0x00025E8C File Offset: 0x00024E8C
	public ek(Stream A_0, d9 A_1, bool A_2) : this(A_0, A_1, am.i, A_2)
	{
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x00025E98 File Offset: 0x00024E98
	public ek(Stream A_0, d9 A_1, am A_2, bool A_3)
	{
		this.a = new b7(A_0, A_1, A_2, false, A_3);
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x00025EB1 File Offset: 0x00024EB1
	public virtual int b()
	{
		return this.a.e;
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x00025EBE File Offset: 0x00024EBE
	public virtual void a(int A_0)
	{
		this.a.e = A_0;
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x00025ECC File Offset: 0x00024ECC
	public virtual long h()
	{
		return this.a.a.d;
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x00025EDE File Offset: 0x00024EDE
	public virtual long d()
	{
		return this.a.a.h;
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x00025EF0 File Offset: 0x00024EF0
	public virtual void g()
	{
		this.a.Close();
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x00025EFD File Offset: 0x00024EFD
	public virtual bool j()
	{
		return this.a.j.CanRead;
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x00025F0F File Offset: 0x00024F0F
	public virtual bool e()
	{
		return false;
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x00025F12 File Offset: 0x00024F12
	public virtual bool c()
	{
		return this.a.j.CanWrite;
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00025F24 File Offset: 0x00024F24
	public virtual void i()
	{
		this.a.Flush();
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x00025F31 File Offset: 0x00024F31
	public virtual long f()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x00025F38 File Offset: 0x00024F38
	public virtual long a()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x00025F3F File Offset: 0x00024F3F
	public virtual void b(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x00025F46 File Offset: 0x00024F46
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		return this.a.Read(A_0, A_1, A_2);
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x00025F56 File Offset: 0x00024F56
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x00025F5D File Offset: 0x00024F5D
	public virtual void a(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x00025F64 File Offset: 0x00024F64
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		this.a.Write(A_0, A_1, A_2);
	}

	// Token: 0x04000394 RID: 916
	internal b7 a;
}
