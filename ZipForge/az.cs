using System;
using System.Collections;
using System.IO;

// Token: 0x02000049 RID: 73
internal class az : bp
{
	// Token: 0x060002CA RID: 714 RVA: 0x00010AB2 File Offset: 0x0000FAB2
	public az() : this(0L, 0L, 0L)
	{
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00010AC0 File Offset: 0x0000FAC0
	public az(string A_0)
	{
		this.b = 1;
		base..ctor();
		this.a = 10;
		FileInfo fileInfo = new FileInfo(A_0);
		this.c = fileInfo.LastWriteTime.ToFileTime();
		this.d = fileInfo.LastAccessTime.ToFileTime();
		this.e = fileInfo.CreationTime.ToFileTime();
		this.f = new az.a[0];
		this.b();
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00010B37 File Offset: 0x0000FB37
	public az(long A_0, long A_1, long A_2)
	{
		this.b = 1;
		base..ctor();
		this.a = 10;
		this.c = A_0;
		this.d = A_1;
		this.e = A_2;
		this.f = new az.a[0];
		this.b();
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00010B78 File Offset: 0x0000FB78
	public new static az a(Stream A_0, long A_1, z A_2)
	{
		A_0.Seek(A_1, SeekOrigin.Current);
		BinaryReader binaryReader = new BinaryReader(A_0);
		ushort num = binaryReader.ReadUInt16();
		if (num != 10)
		{
			throw b2.a(35);
		}
		ushort num2 = binaryReader.ReadUInt16();
		ushort num3 = 0;
		binaryReader.ReadInt32();
		num3 += 4;
		long a_ = 0L;
		long a_2 = 0L;
		long a_3 = 0L;
		ArrayList arrayList = new ArrayList();
		while (num3 < num2)
		{
			ushort num4 = binaryReader.ReadUInt16();
			num3 += 2;
			ushort num5 = binaryReader.ReadUInt16();
			num3 += 2;
			if (num4 == 1)
			{
				a_ = binaryReader.ReadInt64();
				num3 += 8;
				a_2 = binaryReader.ReadInt64();
				num3 += 8;
				a_3 = binaryReader.ReadInt64();
				num3 += 8;
			}
			else
			{
				az.a a = default(az.a);
				a.a = num4;
				a.b = num5;
				a.c = new byte[(int)num5];
				binaryReader.Read(a.c, 0, (int)num5);
				num3 += num5;
				arrayList.Add(a);
			}
		}
		az az = new az(a_, a_2, a_3);
		az.a((az.a[])arrayList.ToArray(typeof(az.a)));
		return az;
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00010CA0 File Offset: 0x0000FCA0
	public override object a()
	{
		az az = new az(this.c, this.d, this.e);
		az.a((az.a[])this.f.Clone());
		az.d = this.d;
		return az;
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00010CE8 File Offset: 0x0000FCE8
	public long e()
	{
		return this.c;
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00010CF0 File Offset: 0x0000FCF0
	public new void c(long A_0)
	{
		this.c = A_0;
		this.b();
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00010CFF File Offset: 0x0000FCFF
	public long f()
	{
		return this.d;
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x00010D07 File Offset: 0x0000FD07
	public new void a(long A_0)
	{
		this.d = A_0;
		this.b();
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00010D16 File Offset: 0x0000FD16
	public long h()
	{
		return this.e;
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00010D1E File Offset: 0x0000FD1E
	public new void b(long A_0)
	{
		this.e = A_0;
		this.b();
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00010D2D File Offset: 0x0000FD2D
	protected az.a[] g()
	{
		return this.f;
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x00010D35 File Offset: 0x0000FD35
	protected new void a(az.a[] A_0)
	{
		this.f = A_0;
		this.b();
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x00010D44 File Offset: 0x0000FD44
	private new ushort d()
	{
		ushort num = 4;
		if (this.c != 0L)
		{
			num += 28;
		}
		if (this.f != null)
		{
			foreach (az.a a in this.f)
			{
				num += 4 + a.b;
			}
		}
		return num;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00010D9C File Offset: 0x0000FD9C
	private new byte[] c()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		int value = 0;
		binaryWriter.Write(value);
		if (this.c != 0L)
		{
			binaryWriter.Write(this.b);
			binaryWriter.Write(24);
			binaryWriter.Write(this.c);
			binaryWriter.Write(this.d);
			binaryWriter.Write(this.e);
		}
		if (this.f != null)
		{
			foreach (az.a a in this.f)
			{
				binaryWriter.Write(a.a);
				binaryWriter.Write(a.b);
				binaryWriter.Write(a.c);
			}
		}
		return memoryStream.ToArray();
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x00010E60 File Offset: 0x0000FE60
	private new void b()
	{
		this.b = this.d();
		this.c = this.c();
	}

	// Token: 0x0400021C RID: 540
	private new const ushort a = 10;

	// Token: 0x0400021D RID: 541
	private new readonly ushort b;

	// Token: 0x0400021E RID: 542
	private new long c;

	// Token: 0x0400021F RID: 543
	private new long d;

	// Token: 0x04000220 RID: 544
	private long e;

	// Token: 0x04000221 RID: 545
	private az.a[] f;

	// Token: 0x0200004A RID: 74
	protected new struct a
	{
		// Token: 0x04000222 RID: 546
		public ushort a;

		// Token: 0x04000223 RID: 547
		public ushort b;

		// Token: 0x04000224 RID: 548
		public byte[] c;
	}
}
