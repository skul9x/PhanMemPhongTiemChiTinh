using System;
using System.IO;

// Token: 0x0200005D RID: 93
internal struct a6
{
	// Token: 0x06000383 RID: 899 RVA: 0x000148B5 File Offset: 0x000138B5
	public uint c()
	{
		return this.a;
	}

	// Token: 0x06000384 RID: 900 RVA: 0x000148BD File Offset: 0x000138BD
	public void a(uint A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000385 RID: 901 RVA: 0x000148C6 File Offset: 0x000138C6
	public ushort d()
	{
		return this.b;
	}

	// Token: 0x06000386 RID: 902 RVA: 0x000148CE File Offset: 0x000138CE
	public void b(ushort A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000387 RID: 903 RVA: 0x000148D7 File Offset: 0x000138D7
	public ushort g()
	{
		return this.c;
	}

	// Token: 0x06000388 RID: 904 RVA: 0x000148DF File Offset: 0x000138DF
	public void a(ushort A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000389 RID: 905 RVA: 0x000148E8 File Offset: 0x000138E8
	public ushort h()
	{
		return this.d;
	}

	// Token: 0x0600038A RID: 906 RVA: 0x000148F0 File Offset: 0x000138F0
	public void d(ushort A_0)
	{
		this.d = A_0;
	}

	// Token: 0x0600038B RID: 907 RVA: 0x000148F9 File Offset: 0x000138F9
	public ushort f()
	{
		return this.e;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00014901 File Offset: 0x00013901
	public void e(ushort A_0)
	{
		this.e = A_0;
	}

	// Token: 0x0600038D RID: 909 RVA: 0x0001490A File Offset: 0x0001390A
	public uint e()
	{
		return this.f;
	}

	// Token: 0x0600038E RID: 910 RVA: 0x00014912 File Offset: 0x00013912
	public void c(uint A_0)
	{
		this.f = A_0;
	}

	// Token: 0x0600038F RID: 911 RVA: 0x0001491B File Offset: 0x0001391B
	public uint j()
	{
		return this.g;
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00014923 File Offset: 0x00013923
	public void b(uint A_0)
	{
		this.g = A_0;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x0001492C File Offset: 0x0001392C
	public ushort b()
	{
		return this.h;
	}

	// Token: 0x06000392 RID: 914 RVA: 0x00014934 File Offset: 0x00013934
	public void c(ushort A_0)
	{
		this.h = A_0;
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0001493D File Offset: 0x0001393D
	public void k()
	{
		this.a = 0U;
		this.b = 0;
		this.c = 0;
		this.d = 0;
		this.e = 0;
		this.f = 0U;
		this.g = 0U;
		this.h = 0;
	}

	// Token: 0x06000394 RID: 916 RVA: 0x00014977 File Offset: 0x00013977
	public static int a()
	{
		return 22;
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0001497C File Offset: 0x0001397C
	public byte[] i()
	{
		byte[] array = new byte[a6.a()];
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.b);
		binaryWriter.Write(this.c);
		binaryWriter.Write(this.d);
		binaryWriter.Write(this.e);
		binaryWriter.Write(this.f);
		binaryWriter.Write(this.g);
		binaryWriter.Write(this.h);
		return array;
	}

	// Token: 0x06000396 RID: 918 RVA: 0x00014A04 File Offset: 0x00013A04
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
		this.f = binaryReader.ReadUInt32();
		this.g = binaryReader.ReadUInt32();
		this.h = binaryReader.ReadUInt16();
	}

	// Token: 0x040002CE RID: 718
	private uint a;

	// Token: 0x040002CF RID: 719
	private ushort b;

	// Token: 0x040002D0 RID: 720
	private ushort c;

	// Token: 0x040002D1 RID: 721
	private ushort d;

	// Token: 0x040002D2 RID: 722
	private ushort e;

	// Token: 0x040002D3 RID: 723
	private uint f;

	// Token: 0x040002D4 RID: 724
	private uint g;

	// Token: 0x040002D5 RID: 725
	private ushort h;
}
