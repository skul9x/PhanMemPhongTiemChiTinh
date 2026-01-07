using System;
using System.IO;

// Token: 0x02000083 RID: 131
internal class bj : d3
{
	// Token: 0x0600047E RID: 1150 RVA: 0x0002577F File Offset: 0x0002477F
	public bj(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(bj.a, A_0, A_1)
	{
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x0002578E File Offset: 0x0002478E
	public bj(object[] A_0) : base(bj.a)
	{
		base.d(A_0);
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x000257A2 File Offset: 0x000247A2
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (int)((ushort)A_0[0]);
	}

	// Token: 0x0400037B RID: 891
	private new static a6 a = eq.a("VERTICALPAGEBREAKS");
}
