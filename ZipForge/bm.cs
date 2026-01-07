using System;
using System.Runtime.CompilerServices;

// Token: 0x02000069 RID: 105
internal abstract class bm
{
	// Token: 0x06000468 RID: 1128
	public abstract void a(j A_0, byte A_1);

	// Token: 0x06000469 RID: 1129
	public abstract bool a(uint A_0, long A_1, bool A_2, byte[] A_3, ref long A_4, ref byte[] A_5);

	// Token: 0x0600046A RID: 1130
	public abstract bool a(int A_0, bool A_1, byte[] A_2, out long A_3);

	// Token: 0x0600046B RID: 1131
	public abstract void a();

	// Token: 0x0600046C RID: 1132 RVA: 0x000199A0 File Offset: 0x000189A0
	[MethodImpl(MethodImplOptions.Synchronized)]
	public void b(bm.a A_0)
	{
		this.a = (bm.a)Delegate.Combine(this.a, A_0);
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x000199B9 File Offset: 0x000189B9
	[MethodImpl(MethodImplOptions.Synchronized)]
	public void a(bm.a A_0)
	{
		this.a = (bm.a)Delegate.Remove(this.a, A_0);
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x000199D2 File Offset: 0x000189D2
	protected void a(byte[] A_0, int A_1, out bool A_2)
	{
		this.a(A_0, A_1, out A_2);
	}

	// Token: 0x0400036C RID: 876
	private bm.a a;

	// Token: 0x0200006A RID: 106
	// (Invoke) Token: 0x06000471 RID: 1137
	public delegate void a(byte[] A_0, int A_1, out bool A_2);
}
