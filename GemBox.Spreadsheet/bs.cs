using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x0200007C RID: 124
internal class bs : ao
{
	// Token: 0x06000455 RID: 1109 RVA: 0x0002525E File Offset: 0x0002425E
	protected override a6 b()
	{
		return bs.a;
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x00025265 File Offset: 0x00024265
	public bs(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x00025274 File Offset: 0x00024274
	public bs(CellRecordHeader A_0, uint A_1)
	{
		int num = 0;
		base.a(BitConverter.GetBytes(A_0.a), ref num);
		base.a(BitConverter.GetBytes(A_0.b), ref num);
		base.a(BitConverter.GetBytes(A_0.c), ref num);
		base.a(BitConverter.GetBytes(A_1), ref num);
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x000252D0 File Offset: 0x000242D0
	public new CellRecordHeader c()
	{
		return new CellRecordHeader(BitConverter.ToUInt16(this.a, 0), BitConverter.ToUInt16(this.a, 2), BitConverter.ToUInt16(this.a, 4));
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x000252FB File Offset: 0x000242FB
	public uint f()
	{
		return BitConverter.ToUInt32(this.a, 6);
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x00025309 File Offset: 0x00024309
	public override string d()
	{
		return this.c().ToString() + " SSTIndex:" + this.f();
	}

	// Token: 0x04000372 RID: 882
	protected new static a6 a = eq.a("LabelSST");
}
