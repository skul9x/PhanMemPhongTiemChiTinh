using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

// Token: 0x02000035 RID: 53
internal class aq : bb
{
	// Token: 0x060001DB RID: 475 RVA: 0x0000BAAC File Offset: 0x0000AAAC
	public override void a(string A_0)
	{
		this.b = A_0;
		if (base.l() == au.a || this.c == null)
		{
			int oemcodePage = CultureInfo.CurrentCulture.TextInfo.OEMCodePage;
			byte[] bytes = Encoding.GetEncoding(oemcodePage).GetBytes(A_0);
			this.a.a(0, 305419896L);
			this.a.a(1, 591751049L);
			this.a.a(2, 878082192L);
			for (int i = 0; i < bytes.Length; i++)
			{
				this.a(bytes[i]);
			}
		}
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000BB3C File Offset: 0x0000AB3C
	public override bool a(string A_0, z A_1)
	{
		if (this.c == null)
		{
			throw new Exception("The file storage start block is empty");
		}
		byte b;
		if (A_1.b(3))
		{
			b = n.a(n.c((uint)A_1.at()));
		}
		else
		{
			b = n.a(n.b(A_1.al()));
		}
		return this.c.a(11) == b;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000BB9C File Offset: 0x0000AB9C
	public override byte[] c()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		foreach (long value in this.a.a)
		{
			binaryWriter.Write(value);
		}
		return memoryStream.ToArray();
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000BBE6 File Offset: 0x0000ABE6
	public override string h()
	{
		return this.b;
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000BBEE File Offset: 0x0000ABEE
	public override void a(au A_0, z A_1)
	{
		base.a(A_0, A_1);
		if (A_0 == au.a)
		{
			this.d = A_1.al();
		}
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000BC07 File Offset: 0x0000AC07
	public override void a()
	{
		this.a = new aq.a();
		this.b = "";
		this.d = 0U;
		this.c = new aq.b();
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000BC34 File Offset: 0x0000AC34
	public override int a(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		for (long num = (long)A_1; num < (long)(A_1 + A_2); num += 1L)
		{
			binaryWriter.Write(this.b(A_0[(int)(checked((IntPtr)num))]));
		}
		Array.Copy(memoryStream.ToArray(), 0, A_3, A_4, A_2);
		return A_2;
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000BC84 File Offset: 0x0000AC84
	public override int b(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		for (long num = (long)A_1; num < (long)(A_1 + A_2); num += 1L)
		{
			byte b = A_0[(int)(checked((IntPtr)num))];
			byte b2 = b ^ this.a(this.a);
			this.a(b2);
			binaryWriter.Write(b2);
		}
		Array.Copy(memoryStream.ToArray(), 0, A_3, A_4, A_2);
		return A_2;
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000BCEC File Offset: 0x0000ACEC
	public override byte[] d()
	{
		if (this.c == null)
		{
			this.c = new aq.b();
		}
		MemoryStream memoryStream = new MemoryStream();
		int num = aq.b.a() - 3;
		if (this.c == null)
		{
			throw new Exception("The file storage start block is empty");
		}
		for (int i = 0; i <= num; i++)
		{
			this.c.a(i, (byte)(new Random(DateTime.Now.Millisecond).Next(int.MaxValue) % 256));
		}
		this.c.a(num + 1, (byte)(this.d >> 16));
		this.c.a(num + 2, (byte)(this.d >> 24));
		for (int j = 0; j <= num + 2; j++)
		{
			byte value = this.b(this.c.a(j));
			memoryStream.WriteByte(value);
		}
		return memoryStream.ToArray();
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000BDCC File Offset: 0x0000ADCC
	public override void b(Stream A_0, long A_1)
	{
		A_0.Position = A_1;
		this.c = new aq.b();
		A_0.Read(this.c.a, 0, aq.b.a());
		byte[] array = this.c.c();
		for (int i = 0; i < array.Length; i++)
		{
			byte b = array[i] ^ this.a(this.a);
			this.a(b);
			array[i] = b;
		}
		this.c.a(array, 0U);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x0000BE47 File Offset: 0x0000AE47
	public override int b()
	{
		return aq.b.a();
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x0000BE4E File Offset: 0x0000AE4E
	public override byte[] e()
	{
		return new byte[0];
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x0000BE56 File Offset: 0x0000AE56
	public override bp g()
	{
		return null;
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x0000BE59 File Offset: 0x0000AE59
	public override void a(Stream A_0, long A_1)
	{
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x0000BE5B File Offset: 0x0000AE5B
	public override int f()
	{
		return 0;
	}

	// Token: 0x060001EA RID: 490 RVA: 0x0000BE5E File Offset: 0x0000AE5E
	public override bool a(z A_0, uint A_1)
	{
		return A_1 != A_0.al();
	}

	// Token: 0x060001EB RID: 491 RVA: 0x0000BE6C File Offset: 0x0000AE6C
	private byte b(byte A_0)
	{
		byte b = this.a(this.a);
		this.a(A_0);
		return b ^ A_0;
	}

	// Token: 0x060001EC RID: 492 RVA: 0x0000BE94 File Offset: 0x0000AE94
	private void a(byte A_0)
	{
		this.a.a(0, (long)((ulong)n.a(A_0, (uint)this.a.a(0))));
		this.a.a(1, this.a.a(1) + (this.a.a(0) & 255L));
		this.a.a(1, this.a.a(1) * 134775813L + 1L);
		this.a.a(2, (long)((ulong)n.a((byte)(this.a.a(1) >> 24), (uint)this.a.a(2))));
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000BF40 File Offset: 0x0000AF40
	private byte a(aq.a A_0)
	{
		long num = this.a.a(2) | 2L;
		num = (long)((ulong)((ushort)(num * (num ^ 1L))));
		return (byte)(num >> 8);
	}

	// Token: 0x0400017A RID: 378
	private new aq.a a = new aq.a();

	// Token: 0x0400017B RID: 379
	private new string b;

	// Token: 0x0400017C RID: 380
	private new aq.b c;

	// Token: 0x0400017D RID: 381
	private new uint d;

	// Token: 0x02000036 RID: 54
	[DefaultMember("Item")]
	internal new class a
	{
		// Token: 0x060001EF RID: 495 RVA: 0x0000BF7D File Offset: 0x0000AF7D
		public long a(int A_0)
		{
			return this.a[A_0];
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000BF87 File Offset: 0x0000AF87
		public void a(int A_0, long A_1)
		{
			this.a[A_0] = A_1;
		}

		// Token: 0x0400017E RID: 382
		internal long[] a = new long[3];
	}

	// Token: 0x02000037 RID: 55
	[DefaultMember("Item")]
	internal new class b
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0000BFA6 File Offset: 0x0000AFA6
		public byte a(int A_0)
		{
			return this.a[A_0];
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000BFB0 File Offset: 0x0000AFB0
		public void a(int A_0, byte A_1)
		{
			this.a[A_0] = A_1;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000BFBB File Offset: 0x0000AFBB
		public static int a()
		{
			return 12;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000BFBF File Offset: 0x0000AFBF
		public void a(byte[] A_0, uint A_1)
		{
			Array.Copy(A_0, (int)A_1, this.a, 0, 12);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000BFD4 File Offset: 0x0000AFD4
		public byte[] c()
		{
			byte[] array = new byte[12];
			Array.Copy(this.a, 0, array, 0, 12);
			return array;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000BFFA File Offset: 0x0000AFFA
		public void b()
		{
			this.a = new byte[12];
		}

		// Token: 0x0400017F RID: 383
		internal byte[] a = new byte[12];
	}
}
