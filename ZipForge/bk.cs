using System;
using System.IO;

// Token: 0x0200006E RID: 110
internal class bk : bm
{
	// Token: 0x06000488 RID: 1160 RVA: 0x0001A1B8 File Offset: 0x000191B8
	public override void a(j A_0, byte A_1)
	{
		this.a = true;
		this.c = A_0;
		this.b = A_1;
		this.e = 8;
		this.d = 50;
		this.f = global::e.a;
		if (A_0 == j.a)
		{
			ba.a(this.d);
		}
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x0001A1F4 File Offset: 0x000191F4
	public override bool a(uint A_0, long A_1, bool A_2, byte[] A_3, ref long A_4, ref byte[] A_5)
	{
		if (!this.a || this.c != j.a)
		{
			throw b2.a(41);
		}
		MemoryStream memoryStream = new MemoryStream();
		if (this.g == null)
		{
			ushort value = (ushort)((e)(this.e - 1) | (e)(this.d - 1 << 4) | this.f << 12);
			memoryStream.Write(BitConverter.GetBytes(value), 0, 2);
			bt.a(this.f, this.e);
			this.g = new MemoryStream();
		}
		this.g.SetLength(0L);
		this.g.Write(A_3, 0, (int)A_1);
		this.g.Seek(0L, SeekOrigin.Begin);
		bt.b(memoryStream, this.g, A_2);
		if (A_2)
		{
			bt.a(memoryStream);
			ba.e();
		}
		A_5 = memoryStream.ToArray();
		A_4 = memoryStream.Length;
		return true;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x0001A2D0 File Offset: 0x000192D0
	public override bool a(int A_0, bool A_1, byte[] A_2, out long A_3)
	{
		A_3 = 0L;
		if (!this.a || this.c != j.b)
		{
			throw b2.a(41);
		}
		if (this.g == null)
		{
			this.g = new MemoryStream();
			this.g.Write(A_2, 0, A_0);
			this.g.Seek(0L, SeekOrigin.Begin);
			ushort num = new BinaryReader(this.g).ReadUInt16();
			this.f = (e)(num >> 12);
			this.d = (num << 4 >> 8) + 1;
			this.e = ((ushort)(num << 12) >> 12) + 1;
			bt.b(this.e, this.f);
			ba.a(this.d);
		}
		else
		{
			byte[] array = new byte[this.g.Length - this.g.Position];
			this.g.Read(array, 0, (int)(this.g.Length - this.g.Position));
			this.g.Seek(0L, SeekOrigin.Begin);
			this.g.SetLength(0L);
			this.g.Write(array, 0, array.Length);
			this.g.Write(A_2, 0, A_0);
			this.g.Seek(0L, SeekOrigin.Begin);
		}
		MemoryStream memoryStream = new MemoryStream();
		bt.a(memoryStream, this.g, A_1);
		byte[] array2 = memoryStream.ToArray();
		A_3 = (long)array2.Length;
		bool flag;
		base.a(array2, array2.Length, out flag);
		if (A_1)
		{
			ba.e();
		}
		return true;
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x0001A44C File Offset: 0x0001944C
	public override void a()
	{
		this.a = false;
		this.g = null;
	}

	// Token: 0x0400037A RID: 890
	private new bool a;

	// Token: 0x0400037B RID: 891
	private byte b;

	// Token: 0x0400037C RID: 892
	private j c;

	// Token: 0x0400037D RID: 893
	private int d;

	// Token: 0x0400037E RID: 894
	private int e;

	// Token: 0x0400037F RID: 895
	private e f;

	// Token: 0x04000380 RID: 896
	private MemoryStream g;
}
