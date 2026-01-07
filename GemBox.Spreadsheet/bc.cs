using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000078 RID: 120
internal class bc : e6
{
	// Token: 0x0600043E RID: 1086 RVA: 0x00024F40 File Offset: 0x00023F40
	public bc(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(bc.a, A_0, A_1)
	{
		object[] array = base.y();
		this.b = (int)((uint)array[0]);
		this.c = (int)((uint)array[1]);
		this.a = (ExcelLongStrings)array[2];
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x00024F8B File Offset: 0x00023F8B
	public bc(object[] A_0) : base(bc.a)
	{
		base.e(A_0);
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x00024F9F File Offset: 0x00023F9F
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return A_2 - 8;
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00024FA4 File Offset: 0x00023FA4
	public override string d()
	{
		return string.Concat(new object[]
		{
			"TotalStringCount:",
			this.b,
			" UniqueStringCount:",
			this.c,
			this.a.ToString()
		});
	}

	// Token: 0x04000369 RID: 873
	private new static a6 a = eq.a("SST");

	// Token: 0x0400036A RID: 874
	public new int b;

	// Token: 0x0400036B RID: 875
	public new int c;
}
