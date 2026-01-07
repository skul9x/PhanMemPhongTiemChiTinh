using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000075 RID: 117
internal class eg : d3
{
	// Token: 0x06000433 RID: 1075 RVA: 0x00024E0B File Offset: 0x00023E0B
	public eg(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(eg.a, A_0, A_1)
	{
		this.b = (ExcelShortString)base.y()[3];
		this.c = (SheetVisibility)base.y()[1];
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x00024E40 File Offset: 0x00023E40
	public eg(ExcelShortString A_0, SheetVisibility A_1, en A_2) : base(eg.a)
	{
		base.b(null);
		this.b = A_0;
		this.c = A_1;
		this.d = A_2;
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x00024E69 File Offset: 0x00023E69
	protected override int a()
	{
		if (this.m() == null)
		{
			return 6 + this.b.e();
		}
		return base.m().Length;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00024E8C File Offset: 0x00023E8C
	protected override void c()
	{
		uint num = (uint)this.d.d;
		base.e(new object[]
		{
			num,
			this.c,
			dm.a,
			this.b
		});
	}

	// Token: 0x04000363 RID: 867
	private new static a6 a = eq.a("BoundSheet");

	// Token: 0x04000364 RID: 868
	public new ExcelShortString b;

	// Token: 0x04000365 RID: 869
	public new SheetVisibility c;

	// Token: 0x04000366 RID: 870
	private new en d;
}
