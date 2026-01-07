using System;

// Token: 0x0200008A RID: 138
internal class bl : c8
{
	// Token: 0x060004AE RID: 1198 RVA: 0x00025DCB File Offset: 0x00024DCB
	public bl(bo A_0) : base(A_0, 8, e8.d)
	{
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x00025DD6 File Offset: 0x00024DD6
	public override void a(byte[] A_0, int A_1)
	{
		this.a = A_0[A_1];
		this.b = BitConverter.ToUInt16(A_0, A_1 + 1);
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x00025DF0 File Offset: 0x00024DF0
	public override byte[] b()
	{
		byte[] array = base.b();
		array[1] = 0;
		return array;
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x00025E09 File Offset: 0x00024E09
	public override string a()
	{
		return string.Empty;
	}

	// Token: 0x0400038C RID: 908
	private new byte a;

	// Token: 0x0400038D RID: 909
	private new ushort b;
}
