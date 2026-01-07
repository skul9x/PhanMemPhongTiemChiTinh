using System;
using System.IO;

// Token: 0x02000082 RID: 130
internal class em : d3
{
	// Token: 0x0600047A RID: 1146 RVA: 0x00025741 File Offset: 0x00024741
	public em(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(em.a, A_0, A_1)
	{
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00025750 File Offset: 0x00024750
	public em(object[] A_0) : base(em.a)
	{
		base.d(A_0);
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00025764 File Offset: 0x00024764
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (int)((ushort)A_0[0]);
	}

	// Token: 0x0400037A RID: 890
	private new static a6 a = eq.a("HORIZONTALPAGEBREAKS");
}
