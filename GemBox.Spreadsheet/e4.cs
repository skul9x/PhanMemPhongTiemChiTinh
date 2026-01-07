using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000084 RID: 132
internal class e4 : en
{
	// Token: 0x06000482 RID: 1154 RVA: 0x000257BD File Offset: 0x000247BD
	public e4(int A_0, BinaryReader A_1, en A_2, bf A_3)
	{
		if (A_0 > 0)
		{
			this.b = new ExcelLongString(A_1);
		}
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x000257D5 File Offset: 0x000247D5
	public e4(ExcelLongString A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x000257E4 File Offset: 0x000247E4
	internal override int g()
	{
		return e4.a.f;
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x000257F0 File Offset: 0x000247F0
	protected override int a()
	{
		if (this.b != null)
		{
			return this.b.e();
		}
		return 0;
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x00025807 File Offset: 0x00024807
	protected override void a(BinaryWriter A_0)
	{
		if (this.b != null)
		{
			this.b.b(A_0);
		}
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x0002581D File Offset: 0x0002481D
	public override string h()
	{
		return e4.a.e;
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00025829 File Offset: 0x00024829
	public override string d()
	{
		return "HeaderStr:" + this.b;
	}

	// Token: 0x0400037C RID: 892
	private new static a6 a = eq.a("HEADER");

	// Token: 0x0400037D RID: 893
	public new ExcelLongString b;
}
