using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000FB RID: 251
internal class fc : MsoBaseRecord
{
	// Token: 0x06000885 RID: 2181 RVA: 0x0003C9AA File Offset: 0x0003B9AA
	public a2 f()
	{
		return (a2)base.Instance;
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0003C9B2 File Offset: 0x0003B9B2
	public new void a(a2 A_0)
	{
		base.Instance = (int)A_0;
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0003C9BB File Offset: 0x0003B9BB
	public new k b()
	{
		return this.c;
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0003C9C3 File Offset: 0x0003B9C3
	public new void a(k A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0003C9CC File Offset: 0x0003B9CC
	public new void a(byte A_0)
	{
		this.b = A_0;
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0003C9E6 File Offset: 0x0003B9E6
	public fc() : base(fc.a, a4.i)
	{
		base.b(null);
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x0003C9FF File Offset: 0x0003B9FF
	public fc(BinaryReader A_0, ushort A_1) : base(fc.a, A_0, a4.i)
	{
		this.c = A_1;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0003CA1C File Offset: 0x0003BA1C
	public override int a(BinaryReader A_0)
	{
		int num = base.a(A_0);
		if (num == 36)
		{
			A_0.ReadBytes(36);
			return num;
		}
		this.b = A_0.ReadByte();
		A_0.ReadBytes(19);
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		A_0.ReadBytes(4);
		A_0.ReadUInt16();
		A_0.ReadUInt16();
		this.c = new k();
		this.c.a(A_0);
		return num;
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0003CA9C File Offset: 0x0003BA9C
	protected override byte[] a(b4 A_0)
	{
		dl dl = new dl();
		byte[] array = this.b().b(A_0);
		if (base.Instance == 5 && this.b().b())
		{
			base.Instance = 6;
		}
		dl.a(this.b, 0);
		byte a_ = 0;
		for (int i = 0; i < 19; i++)
		{
			dl.a(a_, 1 + i);
		}
		dl.a((uint)array.Length, 20);
		dl.a(1U, 24);
		for (int j = 0; j < 8; j++)
		{
			dl.a(a_, 28 + j);
		}
		dl.a(array, 36, 0, array.Length);
		return dl.b();
	}

	// Token: 0x0400059A RID: 1434
	private new static a6 a = eq.a("MSOFBTBSE");

	// Token: 0x0400059B RID: 1435
	private new byte b;

	// Token: 0x0400059C RID: 1436
	private new k c;
}
