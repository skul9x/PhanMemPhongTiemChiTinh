using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x02000085 RID: 133
internal class fb : en
{
	// Token: 0x0600048A RID: 1162 RVA: 0x0002584C File Offset: 0x0002484C
	public fb(int A_0, BinaryReader A_1, en A_2, bf A_3)
	{
		if (A_0 > 0)
		{
			this.b = new ExcelLongString(A_1);
		}
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x00025864 File Offset: 0x00024864
	public fb(ExcelLongString A_0)
	{
		this.b = A_0;
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x00025873 File Offset: 0x00024873
	internal override int g()
	{
		return fb.a.f;
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x0002587F File Offset: 0x0002487F
	protected override int a()
	{
		if (this.b != null)
		{
			return this.b.e();
		}
		return 0;
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00025896 File Offset: 0x00024896
	protected override void a(BinaryWriter A_0)
	{
		if (this.b != null)
		{
			this.b.b(A_0);
		}
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x000258AC File Offset: 0x000248AC
	public override string h()
	{
		return fb.a.e;
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x000258B8 File Offset: 0x000248B8
	public override string d()
	{
		return "FooterStr:" + this.b;
	}

	// Token: 0x0400037E RID: 894
	private new static a6 a = eq.a("FOOTER");

	// Token: 0x0400037F RID: 895
	public new ExcelLongString b;
}
