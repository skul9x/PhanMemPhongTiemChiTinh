using System;
using System.IO;

// Token: 0x0200005B RID: 91
internal struct a
{
	// Token: 0x0600035F RID: 863 RVA: 0x00014561 File Offset: 0x00013561
	public uint c()
	{
		return this.a;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x00014569 File Offset: 0x00013569
	public void c(uint A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000361 RID: 865 RVA: 0x00014572 File Offset: 0x00013572
	public long j()
	{
		return this.b;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0001457A File Offset: 0x0001357A
	public void b(long A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000363 RID: 867 RVA: 0x00014583 File Offset: 0x00013583
	public ushort m()
	{
		return this.c;
	}

	// Token: 0x06000364 RID: 868 RVA: 0x0001458B File Offset: 0x0001358B
	public void a(ushort A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000365 RID: 869 RVA: 0x00014594 File Offset: 0x00013594
	public ushort h()
	{
		return this.d;
	}

	// Token: 0x06000366 RID: 870 RVA: 0x0001459C File Offset: 0x0001359C
	public void b(ushort A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000367 RID: 871 RVA: 0x000145A5 File Offset: 0x000135A5
	public uint d()
	{
		return this.e;
	}

	// Token: 0x06000368 RID: 872 RVA: 0x000145AD File Offset: 0x000135AD
	public void b(uint A_0)
	{
		this.e = A_0;
	}

	// Token: 0x06000369 RID: 873 RVA: 0x000145B6 File Offset: 0x000135B6
	public uint g()
	{
		return this.f;
	}

	// Token: 0x0600036A RID: 874 RVA: 0x000145BE File Offset: 0x000135BE
	public void a(uint A_0)
	{
		this.f = A_0;
	}

	// Token: 0x0600036B RID: 875 RVA: 0x000145C7 File Offset: 0x000135C7
	public long i()
	{
		return this.g;
	}

	// Token: 0x0600036C RID: 876 RVA: 0x000145CF File Offset: 0x000135CF
	public void a(long A_0)
	{
		this.g = A_0;
	}

	// Token: 0x0600036D RID: 877 RVA: 0x000145D8 File Offset: 0x000135D8
	public long f()
	{
		return this.h;
	}

	// Token: 0x0600036E RID: 878 RVA: 0x000145E0 File Offset: 0x000135E0
	public void d(long A_0)
	{
		this.h = A_0;
	}

	// Token: 0x0600036F RID: 879 RVA: 0x000145E9 File Offset: 0x000135E9
	public long e()
	{
		return this.i;
	}

	// Token: 0x06000370 RID: 880 RVA: 0x000145F1 File Offset: 0x000135F1
	public void e(long A_0)
	{
		this.i = A_0;
	}

	// Token: 0x06000371 RID: 881 RVA: 0x000145FA File Offset: 0x000135FA
	public long l()
	{
		return this.j;
	}

	// Token: 0x06000372 RID: 882 RVA: 0x00014602 File Offset: 0x00013602
	public void c(long A_0)
	{
		this.j = A_0;
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0001460C File Offset: 0x0001360C
	public void b()
	{
		this.a = 0U;
		this.b = 0L;
		this.c = 0;
		this.d = 0;
		this.e = 0U;
		this.f = 0U;
		this.g = 0L;
		this.h = 0L;
		this.i = 0L;
		this.j = 0L;
	}

	// Token: 0x06000374 RID: 884 RVA: 0x00014664 File Offset: 0x00013664
	public static int a()
	{
		return 56;
	}

	// Token: 0x06000375 RID: 885 RVA: 0x00014668 File Offset: 0x00013668
	public byte[] k()
	{
		byte[] array = new byte[global::a.a()];
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.b);
		binaryWriter.Write(this.c);
		binaryWriter.Write(this.d);
		binaryWriter.Write(this.e);
		binaryWriter.Write(this.f);
		binaryWriter.Write(this.g);
		binaryWriter.Write(this.h);
		binaryWriter.Write(this.i);
		binaryWriter.Write(this.j);
		return array;
	}

	// Token: 0x06000376 RID: 886 RVA: 0x00014708 File Offset: 0x00013708
	public void a(byte[] A_0, uint A_1)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0)
		{
			Position = (long)((ulong)A_1)
		});
		this.a = binaryReader.ReadUInt32();
		this.b = binaryReader.ReadInt64();
		this.c = binaryReader.ReadUInt16();
		this.d = binaryReader.ReadUInt16();
		this.e = binaryReader.ReadUInt32();
		this.f = binaryReader.ReadUInt32();
		this.g = binaryReader.ReadInt64();
		this.h = binaryReader.ReadInt64();
		this.i = binaryReader.ReadInt64();
		this.j = binaryReader.ReadInt64();
	}

	// Token: 0x040002C0 RID: 704
	private uint a;

	// Token: 0x040002C1 RID: 705
	private long b;

	// Token: 0x040002C2 RID: 706
	private ushort c;

	// Token: 0x040002C3 RID: 707
	private ushort d;

	// Token: 0x040002C4 RID: 708
	private uint e;

	// Token: 0x040002C5 RID: 709
	private uint f;

	// Token: 0x040002C6 RID: 710
	private long g;

	// Token: 0x040002C7 RID: 711
	private long h;

	// Token: 0x040002C8 RID: 712
	private long i;

	// Token: 0x040002C9 RID: 713
	private long j;
}
