using System;
using System.IO;

// Token: 0x02000076 RID: 118
internal class cn : d3
{
	// Token: 0x06000438 RID: 1080 RVA: 0x00024EED File Offset: 0x00023EED
	public cn(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(cn.a, A_0, A_1)
	{
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x00024EFC File Offset: 0x00023EFC
	public cn(object[] A_0) : base(cn.a)
	{
		base.e(A_0);
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x00024F10 File Offset: 0x00023F10
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (int)((ushort)A_0[0]);
	}

	// Token: 0x04000367 RID: 871
	private new static a6 a = eq.a("MergedCells");
}
