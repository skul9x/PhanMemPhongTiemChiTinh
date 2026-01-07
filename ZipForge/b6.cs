using System;
using System.IO;

// Token: 0x02000047 RID: 71
internal class b6 : bp
{
	// Token: 0x060002A9 RID: 681 RVA: 0x0001059B File Offset: 0x0000F59B
	public b6(long A_0, long A_1, long A_2, uint A_3)
	{
		this.a = 1;
		this.c = A_1;
		this.b = A_0;
		this.d = A_2;
		this.e = A_3;
		this.b();
	}

	// Token: 0x060002AA RID: 682 RVA: 0x000105CD File Offset: 0x0000F5CD
	public b6() : this(0L, 0L, 0L, 0U)
	{
	}

	// Token: 0x060002AB RID: 683 RVA: 0x000105DC File Offset: 0x0000F5DC
	public new static b6 a(Stream A_0, long A_1, z A_2)
	{
		A_0.Seek(A_1, SeekOrigin.Current);
		BinaryReader binaryReader = new BinaryReader(A_0);
		ushort num = binaryReader.ReadUInt16();
		if (num != 1)
		{
			throw b2.a(27);
		}
		ushort num2 = binaryReader.ReadUInt16();
		ushort num3 = 0;
		long a_ = binaryReader.ReadInt64();
		num3 += 8;
		long a_2 = binaryReader.ReadInt64();
		num3 += 8;
		long a_3 = -1L;
		uint a_4 = uint.MaxValue;
		if (num3 < num2)
		{
			a_3 = binaryReader.ReadInt64();
			num3 += 8;
			if (num3 < num2)
			{
				a_4 = binaryReader.ReadUInt32();
			}
		}
		return new b6(a_, a_2, a_3, a_4);
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00010660 File Offset: 0x0000F660
	public override int b(bj A_0)
	{
		if (A_0 == bj.b)
		{
			return base.b(A_0);
		}
		return base.g(A_0) - 8 - ((this.d() != uint.MaxValue) ? 4 : 0);
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00010688 File Offset: 0x0000F688
	public override byte[] c(bj A_0)
	{
		if (A_0 == bj.b)
		{
			return base.c(A_0);
		}
		byte[] array = new byte[this.b(A_0)];
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.a(A_0));
		binaryWriter.Write(this.d(A_0));
		return array;
	}

	// Token: 0x060002AE RID: 686 RVA: 0x000106E1 File Offset: 0x0000F6E1
	public override byte[] d(bj A_0)
	{
		return this.e(A_0);
	}

	// Token: 0x060002AF RID: 687 RVA: 0x000106EA File Offset: 0x0000F6EA
	public override ushort a(bj A_0)
	{
		return this.f(A_0);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x000106F4 File Offset: 0x0000F6F4
	public override void a(Stream A_0, long A_1, bj A_2)
	{
		if (A_2 == bj.b)
		{
			base.a(A_0, A_1, A_2);
		}
		A_0.Position = A_1;
		BinaryWriter binaryWriter = new BinaryWriter(A_0);
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.f(A_2));
		binaryWriter.Write(this.e(A_2));
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00010744 File Offset: 0x0000F744
	public override object a()
	{
		return new b6(this.b, this.c, this.d, this.e)
		{
			d = this.d
		};
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0001077C File Offset: 0x0000F77C
	public long f()
	{
		return this.b;
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00010784 File Offset: 0x0000F784
	public new void b(long A_0)
	{
		this.b = A_0;
		this.b();
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00010793 File Offset: 0x0000F793
	public long e()
	{
		return this.c;
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0001079B File Offset: 0x0000F79B
	public new void c(long A_0)
	{
		this.c = A_0;
		this.b();
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x000107AA File Offset: 0x0000F7AA
	public new long c()
	{
		return this.d;
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x000107B2 File Offset: 0x0000F7B2
	public new void a(long A_0)
	{
		this.d = A_0;
		this.b();
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x000107C1 File Offset: 0x0000F7C1
	public new uint d()
	{
		return this.e;
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x000107C9 File Offset: 0x0000F7C9
	public new void a(uint A_0)
	{
		this.e = A_0;
		this.b();
	}

	// Token: 0x060002BA RID: 698 RVA: 0x000107D8 File Offset: 0x0000F7D8
	private new void b()
	{
		this.b = this.f(bj.b);
		this.c = this.e(bj.b);
	}

	// Token: 0x060002BB RID: 699 RVA: 0x000107F4 File Offset: 0x0000F7F4
	private ushort f(bj A_0)
	{
		ushort num = 16;
		if (A_0 != bj.a)
		{
			if (this.d > -1L)
			{
				num += 8;
			}
			if (this.e < 4294967295U)
			{
				num += 4;
			}
		}
		return num;
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00010828 File Offset: 0x0000F828
	private byte[] e(bj A_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(this.b);
		binaryWriter.Write(this.c);
		if (A_0 == bj.b)
		{
			if (this.d > -1L)
			{
				binaryWriter.Write(this.d);
			}
			if (this.e < 4294967295U)
			{
				binaryWriter.Write(this.e);
			}
		}
		return memoryStream.ToArray();
	}

	// Token: 0x04000212 RID: 530
	private new const ushort a = 1;

	// Token: 0x04000213 RID: 531
	private new long b;

	// Token: 0x04000214 RID: 532
	private new long c;

	// Token: 0x04000215 RID: 533
	private new long d;

	// Token: 0x04000216 RID: 534
	private uint e;
}
