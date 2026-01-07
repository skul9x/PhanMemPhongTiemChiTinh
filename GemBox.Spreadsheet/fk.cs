using System;
using System.IO;

// Token: 0x02000071 RID: 113
internal class fk : d3
{
	// Token: 0x06000420 RID: 1056 RVA: 0x00024AFF File Offset: 0x00023AFF
	public fk(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(fk.a, A_0, A_1)
	{
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00024B0E File Offset: 0x00023B0E
	public fk(object[] A_0) : base(fk.a)
	{
		base.d(A_0);
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x00024B22 File Offset: 0x00023B22
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (int)((ushort)A_0[0]);
	}

	// Token: 0x0400035A RID: 858
	private new static a6 a = eq.a("Palette");
}
