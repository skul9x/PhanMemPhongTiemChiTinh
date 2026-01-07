using System;

// Token: 0x0200009C RID: 156
internal class ei : bi
{
	// Token: 0x06000560 RID: 1376 RVA: 0x000277E2 File Offset: 0x000267E2
	internal ei(string A_0, e7 A_1) : base(A_0, A_1)
	{
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x000277EC File Offset: 0x000267EC
	internal ei()
	{
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x000277F4 File Offset: 0x000267F4
	internal static ei b(string A_0, p A_1, string A_2, bool A_3)
	{
		ei ei = new ei();
		ei.c(A_0);
		ei.a(e7.o);
		ei.a(A_1);
		ei.b = A_2;
		ei.a = A_3;
		return ei;
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x0002782C File Offset: 0x0002682C
	internal static ei a(string A_0, p A_1, string A_2, bool A_3)
	{
		ei ei = new ei();
		ei.c(A_0);
		ei.a(e7.p);
		ei.a(A_1);
		ei.b = A_2;
		ei.a = A_3;
		return ei;
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00027864 File Offset: 0x00026864
	internal static ei a(string A_0, p A_1, long A_2, long A_3)
	{
		ei ei = new ei(A_0, e7.q);
		ei.c(A_0);
		ei.a(A_1);
		ei.b(A_2);
		ei.a(A_3);
		return ei;
	}

	// Token: 0x040003C9 RID: 969
	private bool a;

	// Token: 0x040003CA RID: 970
	private string b;
}
