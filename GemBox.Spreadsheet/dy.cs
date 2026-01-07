using System;

// Token: 0x020000A6 RID: 166
internal class dy : c8
{
	// Token: 0x060005A8 RID: 1448 RVA: 0x000283F3 File Offset: 0x000273F3
	public dy() : base(bo.ad, 2, e8.d)
	{
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x000283FF File Offset: 0x000273FF
	public override void a(object[] A_0)
	{
		this.c = (bool)A_0[0];
	}

	// Token: 0x060005AA RID: 1450 RVA: 0x0002840F File Offset: 0x0002740F
	public override void a(byte[] A_0, int A_1)
	{
		this.c = BitConverter.ToBoolean(A_0, A_1);
	}

	// Token: 0x060005AB RID: 1451 RVA: 0x00028420 File Offset: 0x00027420
	public override byte[] b()
	{
		byte[] array = base.b();
		byte[] bytes = BitConverter.GetBytes(this.c);
		bytes.CopyTo(array, 1);
		return array;
	}

	// Token: 0x060005AC RID: 1452 RVA: 0x00028449 File Offset: 0x00027449
	public override string a()
	{
		if (!this.c)
		{
			return dy.b;
		}
		return dy.a;
	}

	// Token: 0x040003E7 RID: 999
	public new static string a = "TRUE";

	// Token: 0x040003E8 RID: 1000
	public new static string b = "FALSE";

	// Token: 0x040003E9 RID: 1001
	private bool c;
}
