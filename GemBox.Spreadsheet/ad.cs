using System;
using System.IO;
using System.Security.Cryptography;

// Token: 0x02000042 RID: 66
internal class ad
{
	// Token: 0x06000258 RID: 600 RVA: 0x00012D79 File Offset: 0x00011D79
	private ad(string A_0, int A_1)
	{
		this.k = A_0;
		this.d = A_1;
	}

	// Token: 0x06000259 RID: 601 RVA: 0x00012D9A File Offset: 0x00011D9A
	private ad()
	{
	}

	// Token: 0x0600025A RID: 602 RVA: 0x00012DB0 File Offset: 0x00011DB0
	public static ad a(string A_0, int A_1)
	{
		ad ad = new ad(A_0, A_1);
		int num = ad.b() / 2;
		ad.a = new byte[num];
		Random random = new Random();
		random.NextBytes(ad.a);
		return ad;
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00012DF0 File Offset: 0x00011DF0
	public static ad a(string A_0, int A_1, Stream A_2)
	{
		ad ad = new ad(A_0, A_1);
		int num = ad.b() / 2;
		ad.a = new byte[num];
		ad.b = new byte[2];
		A_2.Read(ad.a, 0, ad.a.Length);
		A_2.Read(ad.b, 0, ad.b.Length);
		ad.h = (short)((int)ad.b[0] + (int)ad.b[1] * 256);
		if (A_0 != null)
		{
			ad.i = (short)((int)ad.g()[0] + (int)ad.g()[1] * 256);
			if (ad.i != ad.h)
			{
				throw new a9("bad password");
			}
		}
		return ad;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x00012EAB File Offset: 0x00011EAB
	public byte[] g()
	{
		if (!this.l)
		{
			this.a();
		}
		return this.c;
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00012EC1 File Offset: 0x00011EC1
	public byte[] d()
	{
		return this.a;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00012EC9 File Offset: 0x00011EC9
	private int b()
	{
		return this.d / 8;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00012ED3 File Offset: 0x00011ED3
	public int c()
	{
		return this.b() / 2 + 10 + 2;
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00012EE4 File Offset: 0x00011EE4
	public void a(string A_0)
	{
		this.k = A_0;
		if (this.k != null)
		{
			this.i = (short)((int)this.g()[0] + (int)this.g()[1] * 256);
			if (this.i != this.h)
			{
				throw new Exception("bad password");
			}
		}
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00012F38 File Offset: 0x00011F38
	private void a()
	{
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(this.k, this.d(), this.j);
		this.g = rfc2898DeriveBytes.GetBytes(this.b());
		this.e = rfc2898DeriveBytes.GetBytes(this.b());
		this.c = rfc2898DeriveBytes.GetBytes(2);
		this.l = true;
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00012F95 File Offset: 0x00011F95
	public byte[] e()
	{
		if (!this.l)
		{
			this.a();
		}
		return this.g;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00012FAB File Offset: 0x00011FAB
	public byte[] f()
	{
		if (!this.l)
		{
			this.a();
		}
		return this.e;
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00012FC4 File Offset: 0x00011FC4
	public void a(Stream A_0)
	{
		bool flag = false;
		long position = A_0.Position;
		this.f = new byte[10];
		A_0.Read(this.f, 0, this.f.Length);
		if (this.f.Length != this.m.Length)
		{
			flag = true;
		}
		if (!flag)
		{
			for (int i = 0; i < this.f.Length; i++)
			{
				if (this.f[i] != this.m[i])
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			throw new Exception(string.Format("The MAC does not match '{0}' != '{1}'", dz.a(this.f), dz.a(this.m)));
		}
	}

	// Token: 0x040001BB RID: 443
	internal byte[] a;

	// Token: 0x040001BC RID: 444
	internal byte[] b;

	// Token: 0x040001BD RID: 445
	internal byte[] c;

	// Token: 0x040001BE RID: 446
	internal int d;

	// Token: 0x040001BF RID: 447
	private byte[] e;

	// Token: 0x040001C0 RID: 448
	private byte[] f;

	// Token: 0x040001C1 RID: 449
	private byte[] g;

	// Token: 0x040001C2 RID: 450
	private short h;

	// Token: 0x040001C3 RID: 451
	private short i;

	// Token: 0x040001C4 RID: 452
	private int j = 1000;

	// Token: 0x040001C5 RID: 453
	private string k;

	// Token: 0x040001C6 RID: 454
	private bool l;

	// Token: 0x040001C7 RID: 455
	public byte[] m;
}
