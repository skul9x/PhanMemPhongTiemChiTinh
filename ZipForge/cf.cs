using System;
using System.IO;

// Token: 0x02000059 RID: 89
internal class cf
{
	// Token: 0x06000356 RID: 854 RVA: 0x000141C0 File Offset: 0x000131C0
	public void b()
	{
		this.a = 0;
		this.b = 0;
		this.c = 0;
		this.d = 0U;
		this.e = 0;
		this.f = 0;
		this.g = 0;
		this.h = 0;
		this.i = 0U;
		this.j = new byte[16];
		this.k = 0;
		this.l = 0;
	}

	// Token: 0x06000357 RID: 855 RVA: 0x00014227 File Offset: 0x00013227
	public static int a()
	{
		return 50;
	}

	// Token: 0x06000358 RID: 856 RVA: 0x0001422C File Offset: 0x0001322C
	public byte[] c()
	{
		byte[] array = new byte[cf.a()];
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
		binaryWriter.Write(this.l);
		return array;
	}

	// Token: 0x06000359 RID: 857 RVA: 0x000142E4 File Offset: 0x000132E4
	public void a(byte[] A_0, uint A_1)
	{
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(A_0)
		{
			Position = (long)((ulong)A_1)
		});
		this.a = binaryReader.ReadInt32();
		this.b = binaryReader.ReadInt32();
		this.c = binaryReader.ReadInt32();
		this.d = binaryReader.ReadUInt32();
		this.e = binaryReader.ReadInt32();
		this.f = binaryReader.ReadByte();
		this.g = binaryReader.ReadByte();
		this.h = binaryReader.ReadUInt16();
		this.i = binaryReader.ReadUInt32();
		this.j = binaryReader.ReadBytes(16);
		this.k = binaryReader.ReadUInt16();
		this.l = binaryReader.ReadInt32();
	}

	// Token: 0x040002A9 RID: 681
	public int a;

	// Token: 0x040002AA RID: 682
	public int b;

	// Token: 0x040002AB RID: 683
	public int c;

	// Token: 0x040002AC RID: 684
	public uint d;

	// Token: 0x040002AD RID: 685
	public int e;

	// Token: 0x040002AE RID: 686
	public byte f;

	// Token: 0x040002AF RID: 687
	public byte g;

	// Token: 0x040002B0 RID: 688
	public ushort h;

	// Token: 0x040002B1 RID: 689
	public uint i;

	// Token: 0x040002B2 RID: 690
	public byte[] j = new byte[16];

	// Token: 0x040002B3 RID: 691
	public ushort k;

	// Token: 0x040002B4 RID: 692
	public int l;
}
