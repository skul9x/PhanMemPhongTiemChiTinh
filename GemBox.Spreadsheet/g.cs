using System;
using System.Collections;
using System.IO;

// Token: 0x02000073 RID: 115
internal class g : d3
{
	// Token: 0x06000427 RID: 1063 RVA: 0x00024B64 File Offset: 0x00023B64
	public g(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(global::g.a, A_0, A_1)
	{
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x00024B8C File Offset: 0x00023B8C
	public g() : base(global::g.a)
	{
		base.b(null);
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00024BB9 File Offset: 0x00023BB9
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (this.a() - 16) / 4;
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00024BC6 File Offset: 0x00023BC6
	protected override int a()
	{
		if (this.m() == null)
		{
			return 16 + this.d.Count * 4;
		}
		return this.m().Length;
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00024BEC File Offset: 0x00023BEC
	protected override void c()
	{
		object[] array = new object[this.d.Count];
		for (int i = 0; i < this.d.Count; i++)
		{
			array[i] = (uint)((bm)this.d[i]).d;
		}
		base.e(new object[]
		{
			(uint)this.b,
			(uint)this.c,
			array
		});
	}

	// Token: 0x0400035C RID: 860
	private new static a6 a = eq.a("Index");

	// Token: 0x0400035D RID: 861
	public new int b = -1;

	// Token: 0x0400035E RID: 862
	public new int c = -1;

	// Token: 0x0400035F RID: 863
	public new ArrayList d = new ArrayList();
}
