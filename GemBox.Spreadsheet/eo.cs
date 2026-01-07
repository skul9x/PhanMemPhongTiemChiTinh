using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x0200006D RID: 109
internal class eo : d3
{
	// Token: 0x06000402 RID: 1026 RVA: 0x00024622 File Offset: 0x00023622
	internal new void a(ushort[] A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x0002462B File Offset: 0x0002362B
	public eo(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(eo.a, A_0, A_1)
	{
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x0002463A File Offset: 0x0002363A
	public eo() : base(eo.a)
	{
		base.b(null);
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x0002464E File Offset: 0x0002364E
	protected override int a()
	{
		if (this.m() != null)
		{
			return this.m().Length;
		}
		return this.b.Length * 6 + 2;
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x0002466D File Offset: 0x0002366D
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (int)((ushort)A_0[0]);
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x00024678 File Offset: 0x00023678
	protected override void c()
	{
		SheetIndexes[] array = new SheetIndexes[this.b.Length];
		for (int i = 0; i < this.b.Length; i++)
		{
			array[i] = new SheetIndexes(this.b[i]);
		}
		base.e(new object[]
		{
			(ushort)this.b.Length,
			array
		});
	}

	// Token: 0x04000353 RID: 851
	private new static a6 a = eq.a("EXTERNSHEET");

	// Token: 0x04000354 RID: 852
	private new ushort[] b;
}
