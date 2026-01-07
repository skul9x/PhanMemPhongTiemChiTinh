using System;

// Token: 0x02000007 RID: 7
internal class bn : c8
{
	// Token: 0x06000030 RID: 48 RVA: 0x00004F8E File Offset: 0x00003F8E
	public bn() : base(bo.af, 9, e8.d)
	{
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00004F9B File Offset: 0x00003F9B
	public override void a(object[] A_0)
	{
		this.a = (double)A_0[0];
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00004FAB File Offset: 0x00003FAB
	public override void a(byte[] A_0, int A_1)
	{
		this.a = BitConverter.ToDouble(A_0, A_1);
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00004FBC File Offset: 0x00003FBC
	public override byte[] b()
	{
		byte[] array = base.b();
		byte[] bytes = BitConverter.GetBytes(this.a);
		bytes.CopyTo(array, 1);
		return array;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00004FE5 File Offset: 0x00003FE5
	public override string a()
	{
		return this.a.ToString();
	}

	// Token: 0x04000019 RID: 25
	private new double a;
}
