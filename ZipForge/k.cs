using System;
using System.IO;

// Token: 0x0200005C RID: 92
internal struct k
{
	// Token: 0x06000377 RID: 887 RVA: 0x000147A3 File Offset: 0x000137A3
	public uint b()
	{
		return this.a;
	}

	// Token: 0x06000378 RID: 888 RVA: 0x000147AB File Offset: 0x000137AB
	public void b(uint A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000379 RID: 889 RVA: 0x000147B4 File Offset: 0x000137B4
	public uint d()
	{
		return this.b;
	}

	// Token: 0x0600037A RID: 890 RVA: 0x000147BC File Offset: 0x000137BC
	public void a(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x0600037B RID: 891 RVA: 0x000147C5 File Offset: 0x000137C5
	public long e()
	{
		return this.c;
	}

	// Token: 0x0600037C RID: 892 RVA: 0x000147CD File Offset: 0x000137CD
	public void a(long A_0)
	{
		this.c = A_0;
	}

	// Token: 0x0600037D RID: 893 RVA: 0x000147D6 File Offset: 0x000137D6
	public uint f()
	{
		return this.d;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x000147DE File Offset: 0x000137DE
	public void c(uint A_0)
	{
		this.d = A_0;
	}

	// Token: 0x0600037F RID: 895 RVA: 0x000147E7 File Offset: 0x000137E7
	public void g()
	{
		this.a = 0U;
		this.b = 0U;
		this.c = 0L;
		this.d = 0U;
	}

	// Token: 0x06000380 RID: 896 RVA: 0x00014806 File Offset: 0x00013806
	public static int a()
	{
		return 20;
	}

	// Token: 0x06000381 RID: 897 RVA: 0x0001480C File Offset: 0x0001380C
	public void a(byte[] A_0, uint A_1)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0)
		{
			Position = (long)((ulong)A_1)
		});
		this.a = binaryReader.ReadUInt32();
		this.b = binaryReader.ReadUInt32();
		this.c = binaryReader.ReadInt64();
		this.d = binaryReader.ReadUInt32();
	}

	// Token: 0x06000382 RID: 898 RVA: 0x00014860 File Offset: 0x00013860
	public byte[] c()
	{
		byte[] array = new byte[k.a()];
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.b);
		binaryWriter.Write(this.c);
		binaryWriter.Write(this.d);
		return array;
	}

	// Token: 0x040002CA RID: 714
	private uint a;

	// Token: 0x040002CB RID: 715
	private uint b;

	// Token: 0x040002CC RID: 716
	private long c;

	// Token: 0x040002CD RID: 717
	private uint d;
}
