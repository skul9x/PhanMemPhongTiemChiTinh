using System;
using System.IO;

// Token: 0x02000080 RID: 128
internal class dt : d3
{
	// Token: 0x06000473 RID: 1139 RVA: 0x000256D5 File Offset: 0x000246D5
	public dt(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(dt.a, A_0, A_1)
	{
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x000256E4 File Offset: 0x000246E4
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (A_2 - 6) / 6;
	}

	// Token: 0x04000378 RID: 888
	private new static a6 a = eq.a("MulRK");
}
