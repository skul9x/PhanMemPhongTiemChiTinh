using System;

// Token: 0x0200006B RID: 107
internal class bz : bm
{
	// Token: 0x06000474 RID: 1140 RVA: 0x000199EA File Offset: 0x000189EA
	public override void a(j A_0, byte A_1)
	{
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x000199EC File Offset: 0x000189EC
	public override bool a(uint A_0, long A_1, bool A_2, byte[] A_3, ref long A_4, ref byte[] A_5)
	{
		A_5 = new byte[A_1];
		Array.Copy(A_3, 0, A_5, 0, (int)A_1);
		A_4 = A_1;
		return true;
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x00019A0C File Offset: 0x00018A0C
	public override bool a(int A_0, bool A_1, byte[] A_2, out long A_3)
	{
		bool flag;
		base.a(A_2, A_0, out flag);
		A_3 = (long)A_0;
		return true;
	}

	// Token: 0x06000477 RID: 1143 RVA: 0x00019A29 File Offset: 0x00018A29
	public override void a()
	{
	}
}
