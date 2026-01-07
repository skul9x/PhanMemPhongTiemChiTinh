using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000F4 RID: 244
internal class j : MsoBaseRecord
{
	// Token: 0x06000856 RID: 2134 RVA: 0x0003BF27 File Offset: 0x0003AF27
	public new void a(uint A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x0003BF30 File Offset: 0x0003AF30
	public new void a(bool A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x0003BF4A File Offset: 0x0003AF4A
	public j() : base(global::j.a, a4.q)
	{
		base.Version = 2;
		base.b(null);
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x0003BF6A File Offset: 0x0003AF6A
	public j(BinaryReader A_0) : base(global::j.a, A_0, a4.q)
	{
		base.Version = 2;
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x0003BF84 File Offset: 0x0003AF84
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		this.b = A_0.ReadUInt32();
		uint num = A_0.ReadUInt32();
		this.c = ((num & 4U) == 1U);
		return result;
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x0003BFBC File Offset: 0x0003AFBC
	protected override byte[] a(b4 A_0)
	{
		byte[] array = new byte[8];
		BitConverter.GetBytes(this.b).CopyTo(array, 0);
		array[4] = (this.c ? 4 : 0);
		array[5] = 10;
		array[6] = 0;
		array[7] = 0;
		return array;
	}

	// Token: 0x0400058C RID: 1420
	private new static a6 a = eq.a("MSOFBTSP");

	// Token: 0x0400058D RID: 1421
	private new uint b;

	// Token: 0x0400058E RID: 1422
	private new bool c;
}
