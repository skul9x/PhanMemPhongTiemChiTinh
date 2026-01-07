using System;
using System.IO;

// Token: 0x02000025 RID: 37
internal class cg : Stream
{
	// Token: 0x06000181 RID: 385 RVA: 0x0000C52A File Offset: 0x0000B52A
	public cg(Stream A_0, e3 A_1, ef A_2)
	{
		this.a = A_1;
		this.b = A_0;
		this.c = A_2;
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000C548 File Offset: 0x0000B548
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		if (this.c == ef.a)
		{
			throw new NotImplementedException();
		}
		byte[] array = new byte[A_2];
		int num = this.b.Read(array, 0, A_2);
		byte[] array2 = this.a.a(array, num);
		for (int i = 0; i < num; i++)
		{
			A_0[A_1 + i] = array2[i];
		}
		return num;
	}

	// Token: 0x06000183 RID: 387 RVA: 0x0000C59C File Offset: 0x0000B59C
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		if (this.c == ef.b)
		{
			throw new NotImplementedException();
		}
		byte[] array;
		if (A_1 != 0)
		{
			array = new byte[A_2];
			for (int i = 0; i < A_2; i++)
			{
				array[i] = A_0[A_1 + i];
			}
		}
		else
		{
			array = A_0;
		}
		byte[] array2 = this.a.b(array, A_2);
		this.b.Write(array2, 0, array2.Length);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x0000C5FA File Offset: 0x0000B5FA
	public virtual bool f()
	{
		return this.c == ef.b;
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000C605 File Offset: 0x0000B605
	public virtual bool c()
	{
		return false;
	}

	// Token: 0x06000186 RID: 390 RVA: 0x0000C608 File Offset: 0x0000B608
	public virtual bool b()
	{
		return this.c == ef.a;
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000C613 File Offset: 0x0000B613
	public virtual void d()
	{
	}

	// Token: 0x06000188 RID: 392 RVA: 0x0000C615 File Offset: 0x0000B615
	public virtual long e()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000189 RID: 393 RVA: 0x0000C61C File Offset: 0x0000B61C
	public virtual long a()
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600018A RID: 394 RVA: 0x0000C623 File Offset: 0x0000B623
	public virtual void b(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000C62A File Offset: 0x0000B62A
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600018C RID: 396 RVA: 0x0000C631 File Offset: 0x0000B631
	public virtual void a(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04000101 RID: 257
	private e3 a;

	// Token: 0x04000102 RID: 258
	private Stream b;

	// Token: 0x04000103 RID: 259
	private ef c;
}
