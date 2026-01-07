using System;
using System.IO;

// Token: 0x020000B7 RID: 183
internal class ez : d3
{
	// Token: 0x06000678 RID: 1656 RVA: 0x0002D46D File Offset: 0x0002C46D
	public new void a(ushort A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x0002D476 File Offset: 0x0002C476
	public ez(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(ez.a, A_0, A_1)
	{
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x0002D485 File Offset: 0x0002C485
	public ez() : base(ez.a)
	{
		base.b(null);
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x0002D49C File Offset: 0x0002C49C
	protected override void c()
	{
		base.e(new object[]
		{
			this.b
		});
	}

	// Token: 0x04000429 RID: 1065
	private new static a6 a = eq.a("SUPBOOK");

	// Token: 0x0400042A RID: 1066
	private new ushort b;
}
