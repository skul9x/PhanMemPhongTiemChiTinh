using System;

// Token: 0x02000099 RID: 153
internal class bi : EventArgs
{
	// Token: 0x0600054A RID: 1354 RVA: 0x0002763E File Offset: 0x0002663E
	internal bi()
	{
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00027646 File Offset: 0x00026646
	internal bi(string A_0, e7 A_1)
	{
		this.d = A_0;
		this.c = A_1;
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x0002765C File Offset: 0x0002665C
	public void a(int A_0)
	{
		this.a = A_0;
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00027665 File Offset: 0x00026665
	public void a(p A_0)
	{
		this.b = A_0;
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0002766E File Offset: 0x0002666E
	public bool a()
	{
		return false;
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00027671 File Offset: 0x00026671
	public void a(e7 A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x0002767A File Offset: 0x0002667A
	public void c(string A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x00027683 File Offset: 0x00026683
	public void b(long A_0)
	{
		this.e = A_0;
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x0002768C File Offset: 0x0002668C
	public void a(long A_0)
	{
		this.f = A_0;
	}

	// Token: 0x040003C2 RID: 962
	private int a;

	// Token: 0x040003C3 RID: 963
	private p b;

	// Token: 0x040003C4 RID: 964
	private e7 c;

	// Token: 0x040003C5 RID: 965
	private string d;

	// Token: 0x040003C6 RID: 966
	private long e;

	// Token: 0x040003C7 RID: 967
	private long f;
}
