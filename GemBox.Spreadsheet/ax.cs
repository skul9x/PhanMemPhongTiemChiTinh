using System;
using System.IO;

// Token: 0x0200007D RID: 125
internal class ax : ao
{
	// Token: 0x0600045C RID: 1116 RVA: 0x0002533C File Offset: 0x0002433C
	protected override a6 b()
	{
		return ax.a;
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00025343 File Offset: 0x00024343
	public ax(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x00025350 File Offset: 0x00024350
	public ax(ushort A_0, ushort A_1, ushort A_2, ushort A_3, al A_4, ushort A_5)
	{
		int num = 0;
		base.a(BitConverter.GetBytes(A_0), ref num);
		base.a(BitConverter.GetBytes(A_1), ref num);
		base.a(BitConverter.GetBytes(A_2), ref num);
		base.a(BitConverter.GetBytes(A_3), ref num);
		base.a(new byte[4], ref num);
		base.a(BitConverter.GetBytes((ushort)A_4), ref num);
		base.a(BitConverter.GetBytes(A_5), ref num);
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x000253CA File Offset: 0x000243CA
	public ushort k()
	{
		return BitConverter.ToUInt16(this.a, 0);
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x000253D8 File Offset: 0x000243D8
	public new ushort c()
	{
		return BitConverter.ToUInt16(this.a, 2);
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x000253E6 File Offset: 0x000243E6
	public ushort i()
	{
		return BitConverter.ToUInt16(this.a, 4);
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x000253F4 File Offset: 0x000243F4
	public ushort j()
	{
		return BitConverter.ToUInt16(this.a, 6);
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x00025402 File Offset: 0x00024402
	public al f()
	{
		return (al)BitConverter.ToUInt16(this.a, 12);
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x00025411 File Offset: 0x00024411
	public int l()
	{
		return (int)(BitConverter.ToUInt16(this.a, 14) & 4095);
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x00025428 File Offset: 0x00024428
	public override string d()
	{
		return string.Concat(new object[]
		{
			"RowIndex:",
			this.k(),
			" FirstColumn:",
			this.c(),
			" ColumnAfterLast:",
			this.i(),
			" RowHeight:",
			this.j(),
			" Options:",
			this.f(),
			" StyleIndex:",
			this.l()
		});
	}

	// Token: 0x04000373 RID: 883
	protected new static a6 a = eq.a("Row");
}
