using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x0200007E RID: 126
internal class c6 : en
{
	// Token: 0x06000467 RID: 1127 RVA: 0x000254DB File Offset: 0x000244DB
	public c6(int A_0, BinaryReader A_1, en A_2, bf A_3)
	{
		this.b = new CellRecordHeader(A_1);
		this.c = A_1.ReadUInt32();
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x000254FB File Offset: 0x000244FB
	public c6(CellRecordHeader A_0, uint A_1)
	{
		this.b = A_0;
		this.c = A_1;
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x00025511 File Offset: 0x00024511
	internal override int g()
	{
		return c6.a.f;
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x0002551D File Offset: 0x0002451D
	protected override int a()
	{
		return c6.a.g;
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x00025529 File Offset: 0x00024529
	protected override void a(BinaryWriter A_0)
	{
		this.b.b(A_0);
		A_0.Write(this.c);
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00025543 File Offset: 0x00024543
	public override string h()
	{
		return c6.a.e;
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x0002554F File Offset: 0x0002454F
	public override string d()
	{
		return this.b.ToString() + " Val:" + this.c;
	}

	// Token: 0x04000374 RID: 884
	private new static a6 a = eq.a("RK");

	// Token: 0x04000375 RID: 885
	public new CellRecordHeader b;

	// Token: 0x04000376 RID: 886
	public new uint c;
}
