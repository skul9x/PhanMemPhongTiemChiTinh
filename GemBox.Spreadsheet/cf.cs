using System;

// Token: 0x02000061 RID: 97
internal class cf : c8
{
	// Token: 0x06000395 RID: 917 RVA: 0x000231D8 File Offset: 0x000221D8
	public cc d()
	{
		return this.a;
	}

	// Token: 0x06000396 RID: 918 RVA: 0x000231E0 File Offset: 0x000221E0
	public byte c()
	{
		return this.a.a();
	}

	// Token: 0x06000397 RID: 919 RVA: 0x000231ED File Offset: 0x000221ED
	public cf(bo A_0) : base(A_0, 3, e8.e)
	{
	}

	// Token: 0x06000398 RID: 920 RVA: 0x000231F8 File Offset: 0x000221F8
	public override void a(object[] A_0)
	{
		this.a = bz.a().b(A_0[0] as string);
	}

	// Token: 0x06000399 RID: 921 RVA: 0x00023214 File Offset: 0x00022214
	public override void a(byte[] A_0, int A_1)
	{
		ushort a_ = BitConverter.ToUInt16(A_0, A_1);
		this.a = bz.a().a(a_);
	}

	// Token: 0x0600039A RID: 922 RVA: 0x0002323C File Offset: 0x0002223C
	public override byte[] b()
	{
		byte[] array = base.b();
		byte[] bytes = BitConverter.GetBytes(this.a.e());
		bytes.CopyTo(array, 1);
		return array;
	}

	// Token: 0x0600039B RID: 923 RVA: 0x0002326A File Offset: 0x0002226A
	public override string a()
	{
		return this.a.d().ToUpper();
	}

	// Token: 0x040002A8 RID: 680
	private new cc a;
}
