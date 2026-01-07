using System;

// Token: 0x0200009B RID: 155
internal class b9 : bi
{
	// Token: 0x0600055A RID: 1370 RVA: 0x00027746 File Offset: 0x00026746
	internal b9(string A_0, bool A_1, int A_2, int A_3, p A_4) : base(A_0, A_1 ? e7.g : e7.h)
	{
		base.a(A_2);
		base.a(A_4);
		this.a = A_3;
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x0002776D File Offset: 0x0002676D
	internal b9()
	{
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00027775 File Offset: 0x00026775
	internal b9(string A_0, e7 A_1) : base(A_0, A_1)
	{
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00027780 File Offset: 0x00026780
	internal static b9 a(string A_0, p A_1, long A_2, long A_3)
	{
		b9 b = new b9(A_0, e7.n);
		b.c(A_0);
		b.a(A_1);
		b.b(A_2);
		b.a(A_3);
		return b;
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x000277B4 File Offset: 0x000267B4
	internal static b9 b(string A_0)
	{
		return new b9(A_0, e7.f);
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x000277CC File Offset: 0x000267CC
	internal static b9 a(string A_0)
	{
		return new b9(A_0, e7.i);
	}

	// Token: 0x040003C8 RID: 968
	private int a;
}
