using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000028 RID: 40
internal class au : MsoBaseRecord
{
	// Token: 0x060001B5 RID: 437 RVA: 0x0000E66A File Offset: 0x0000D66A
	internal new void a(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x0000E673 File Offset: 0x0000D673
	public new void b(uint A_0)
	{
		this.c = A_0;
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000E68D File Offset: 0x0000D68D
	public au() : base(au.a, a4.k)
	{
		base.Instance = 1;
		base.b(null);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x0000E6AD File Offset: 0x0000D6AD
	public au(BinaryReader A_0) : base(au.a, A_0, a4.k)
	{
		base.Instance = 1;
	}

	// Token: 0x060001BA RID: 442 RVA: 0x0000E6C8 File Offset: 0x0000D6C8
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		this.b = A_0.ReadUInt32();
		this.c = A_0.ReadUInt32();
		return result;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x0000E6F8 File Offset: 0x0000D6F8
	protected override byte[] a(b4 A_0)
	{
		byte[] array = new byte[8];
		BitConverter.GetBytes(this.b).CopyTo(array, 0);
		BitConverter.GetBytes(this.c).CopyTo(array, 4);
		return array;
	}

	// Token: 0x04000167 RID: 359
	private new static a6 a = eq.a("MSOFBTDG");

	// Token: 0x04000168 RID: 360
	private new uint b;

	// Token: 0x04000169 RID: 361
	private new uint c;
}
