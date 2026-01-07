using System;
using System.Collections;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000F2 RID: 242
internal class bw : MsoBaseRecord
{
	// Token: 0x06000850 RID: 2128 RVA: 0x0003BE75 File Offset: 0x0003AE75
	public bw() : base(bw.a, a4.w)
	{
		base.b(null);
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x0003BE99 File Offset: 0x0003AE99
	public bw(BinaryReader A_0) : base(bw.a, A_0, a4.w)
	{
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x0003BEB7 File Offset: 0x0003AEB7
	public new void a(d3 A_0)
	{
		this.b.Add(A_0);
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0003BEC8 File Offset: 0x0003AEC8
	public override int a(BinaryReader A_0)
	{
		return base.a(A_0);
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x0003BEE0 File Offset: 0x0003AEE0
	public override byte[] b(b4 A_0)
	{
		byte[] result = base.b(A_0);
		A_0.c().Add(this.b);
		A_0.a().Add(A_0.b());
		return result;
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0003BF1F File Offset: 0x0003AF1F
	protected override byte[] a(b4 A_0)
	{
		return new byte[0];
	}

	// Token: 0x0400057E RID: 1406
	private new static a6 a = eq.a("MSOFBTCLIENTDATA");

	// Token: 0x0400057F RID: 1407
	private new ArrayList b = new ArrayList();
}
