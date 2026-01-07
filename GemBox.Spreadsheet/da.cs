using System;

// Token: 0x020000AB RID: 171
internal abstract class da : b0
{
	// Token: 0x060005C1 RID: 1473 RVA: 0x0002897D File Offset: 0x0002797D
	public da(e0 A_0)
	{
		this.a = A_0;
	}

	// Token: 0x060005C2 RID: 1474 RVA: 0x0002898C File Offset: 0x0002798C
	protected void c()
	{
		this.a();
		this.a.a(this);
	}

	// Token: 0x060005C3 RID: 1475
	protected new abstract void a();

	// Token: 0x040003F3 RID: 1011
	protected new e0 a;
}
