using System;
using System.IO;

// Token: 0x0200005A RID: 90
internal struct bd
{
	// Token: 0x0600035B RID: 859 RVA: 0x000143B0 File Offset: 0x000133B0
	public void b()
	{
		this.a = 0U;
		this.b = 0;
		this.c = 0;
		this.d = 0;
		this.e = 0;
		this.f = 0;
		this.g = 0U;
		this.h = 0U;
		this.i = 0U;
		this.j = 0;
		this.k = 0;
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0001440A File Offset: 0x0001340A
	public static int a()
	{
		return 30;
	}

	// Token: 0x0600035D RID: 861 RVA: 0x00014410 File Offset: 0x00013410
	public void a(byte[] A_0, uint A_1)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0)
		{
			Position = (long)((ulong)A_1)
		});
		this.a = binaryReader.ReadUInt32();
		this.b = binaryReader.ReadUInt16();
		this.c = binaryReader.ReadUInt16();
		this.d = binaryReader.ReadUInt16();
		this.e = binaryReader.ReadUInt16();
		this.f = binaryReader.ReadUInt16();
		this.g = binaryReader.ReadUInt32();
		this.h = binaryReader.ReadUInt32();
		this.i = binaryReader.ReadUInt32();
		this.j = binaryReader.ReadUInt16();
		this.k = binaryReader.ReadUInt16();
	}

	// Token: 0x0600035E RID: 862 RVA: 0x000144B8 File Offset: 0x000134B8
	public byte[] c()
	{
		byte[] array = new byte[bd.a()];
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
		binaryWriter.Write(this.k);
		return array;
	}

	// Token: 0x040002B5 RID: 693
	public uint a;

	// Token: 0x040002B6 RID: 694
	public ushort b;

	// Token: 0x040002B7 RID: 695
	public ushort c;

	// Token: 0x040002B8 RID: 696
	public ushort d;

	// Token: 0x040002B9 RID: 697
	public ushort e;

	// Token: 0x040002BA RID: 698
	public ushort f;

	// Token: 0x040002BB RID: 699
	public uint g;

	// Token: 0x040002BC RID: 700
	public uint h;

	// Token: 0x040002BD RID: 701
	public uint i;

	// Token: 0x040002BE RID: 702
	public ushort j;

	// Token: 0x040002BF RID: 703
	public ushort k;
}
