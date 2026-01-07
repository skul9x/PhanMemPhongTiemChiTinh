using System;
using System.IO;

// Token: 0x0200000D RID: 13
internal sealed class fr : IDisposable
{
	// Token: 0x06000076 RID: 118 RVA: 0x00005893 File Offset: 0x00004893
	public void b()
	{
		this.c();
	}

	// Token: 0x06000077 RID: 119 RVA: 0x0000589B File Offset: 0x0000489B
	public void c()
	{
		if (this.b != null)
		{
			if (this.b.d)
			{
				this.b.c.Close();
			}
			this.b = null;
		}
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000058CC File Offset: 0x000048CC
	public void a(string A_0, bool A_1)
	{
		FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		try
		{
			this.a(fileStream, A_1);
		}
		finally
		{
			if (A_1)
			{
				if (this.b != null)
				{
					this.b.d = true;
				}
			}
			else
			{
				fileStream.Close();
			}
		}
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00005920 File Offset: 0x00004920
	public void a(Stream A_0, bool A_1)
	{
		if (A_0 == null)
		{
			throw new u("Stream argument can't be null.");
		}
		if (A_0.Length < 512L)
		{
			throw new u("Reading error: file is not a valid OLE2 Compound File.");
		}
		this.c();
		cw cw = new cw(this, A_0);
		if (A_1)
		{
			this.b = cw;
			return;
		}
		this.e().c();
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00005978 File Offset: 0x00004978
	public void a(string A_0)
	{
		using (FileStream fileStream = new FileStream(A_0, FileMode.Create))
		{
			this.a(fileStream);
		}
	}

	// Token: 0x0600007B RID: 123 RVA: 0x000059B0 File Offset: 0x000049B0
	public void a(Stream A_0)
	{
		if (A_0 == null)
		{
			throw new u("Stream argument can't be null.");
		}
		new et(this, A_0);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x000059C8 File Offset: 0x000049C8
	public bq e()
	{
		if (this.c == null)
		{
			this.c = new bq("Root Entry");
		}
		return this.c;
	}

	// Token: 0x0600007D RID: 125 RVA: 0x000059E8 File Offset: 0x000049E8
	internal byte[] a()
	{
		return fr.a(this.f, 16);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000059F7 File Offset: 0x000049F7
	internal void b(byte[] A_0)
	{
		fr.a(A_0, 16, ref this.f);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00005A07 File Offset: 0x00004A07
	internal byte[] d()
	{
		return fr.a(this.g, 10);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00005A16 File Offset: 0x00004A16
	internal void c(byte[] A_0)
	{
		fr.a(A_0, 10, ref this.g);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00005A26 File Offset: 0x00004A26
	internal byte[] f()
	{
		return fr.a(this.h, 4);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00005A34 File Offset: 0x00004A34
	internal void a(byte[] A_0)
	{
		fr.a(A_0, 4, ref this.h);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00005A43 File Offset: 0x00004A43
	internal static byte[] a(byte[] A_0, int A_1)
	{
		if (A_0 != null)
		{
			return A_0;
		}
		return new byte[A_1];
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00005A50 File Offset: 0x00004A50
	internal static void a(byte[] A_0, int A_1, ref byte[] A_2)
	{
		if (A_0.Length != A_1)
		{
			throw new u("Internal error: wrong data size.");
		}
		A_2 = A_0;
	}

	// Token: 0x0400002B RID: 43
	internal const ushort a = 65534;

	// Token: 0x0400002C RID: 44
	private cw b;

	// Token: 0x0400002D RID: 45
	internal bq c;

	// Token: 0x0400002E RID: 46
	internal ushort d = 62;

	// Token: 0x0400002F RID: 47
	internal ushort e = 3;

	// Token: 0x04000030 RID: 48
	private byte[] f;

	// Token: 0x04000031 RID: 49
	private byte[] g;

	// Token: 0x04000032 RID: 50
	private byte[] h;
}
